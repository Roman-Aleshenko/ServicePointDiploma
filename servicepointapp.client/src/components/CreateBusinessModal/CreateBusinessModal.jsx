import { useState, useEffect, useRef, useCallback } from 'react';
import api from '../../services/api';
import Button from '../UI/Button';
import Input from '../UI/Input';
import styles from './CreateBusinessModal.module.css';

const GEOCODER_API_KEY = 'e31f4198-91f5-4411-9bb4-cc9c63e0b94d';

const CreateBusinessModal = ({ onClose, onSuccess }) => {
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [address, setAddress] = useState('');
  const [coords, setCoords] = useState(null);
  const [msg, setMsg] = useState('');
  const [loading, setLoading] = useState(false);
  const [errors, setErrors] = useState({});
  const [suggestions, setSuggestions] = useState([]);
  const [showSuggestions, setShowSuggestions] = useState(false);
  const [suggestLoading, setSuggestLoading] = useState(false);

  const mapRef = useRef(null);
  const placemarkRef = useRef(null);
  const suggestTimerRef = useRef(null);
  // ✅ ref на сам DOM-элемент контейнера карты
  const mapContainerRef = useRef(null);

  const placeMarker = useCallback((newCoords, addressText = '') => {
    if (!mapRef.current) {
      console.warn('Карта не готова');
      return;
    }

    if (placemarkRef.current) {
      placemarkRef.current.geometry.setCoordinates(newCoords);
      placemarkRef.current.properties.set({
        balloonContent: addressText || 'Выбранный адрес',
        hintContent: addressText || 'Точка на карте',
      });
    } else {
      placemarkRef.current = new window.ymaps.Placemark(
        newCoords,
        {
          balloonContent: addressText || 'Выбранный адрес',
          hintContent: addressText || 'Точка на карте',
        },
        {
          preset: 'islands#redDotIcon',
          draggable: false,
        }
      );
      mapRef.current.geoObjects.add(placemarkRef.current);
    }

    // ✅ zoom передаём прямо в panTo, setTimeout убран
    mapRef.current.panTo(newCoords, {
      flying: true,
      duration: 300,
      zoom: 17,
    });
  }, []);

  // ✅ Инициализируем карту только когда контейнер появился в DOM
  useEffect(() => {
    // mapContainerRef.current будет null если компонент не смонтирован
    if (!mapContainerRef.current) return;

    window.ymaps.ready(() => {
      // Защита от двойной инициализации
      if (mapRef.current) return;

      mapRef.current = new window.ymaps.Map(mapContainerRef.current, {
        center: [55.75, 37.62],
        zoom: 9,
        controls: ['zoomControl'],
      });

      mapRef.current.events.add('click', async (e) => {
        const newCoords = e.get('coords');
        setCoords(newCoords);
        placeMarker(newCoords, 'Определение адреса...');

        try {
          const [lat, lon] = newCoords;
          const url = `https://geocode-maps.yandex.ru/1.x/?apikey=${GEOCODER_API_KEY}&format=json&geocode=${lon},${lat}&results=1&lang=ru_RU`;
          const response = await fetch(url);
          const data = await response.json();
          const geoObjects = data.response.GeoObjectCollection.featureMember;
          if (geoObjects.length > 0) {
            const newAddress = geoObjects[0].GeoObject.metaDataProperty.GeocoderMetaData.text;
            setAddress(newAddress);
            placeMarker(newCoords, newAddress);
            setSuggestions([]);
            setShowSuggestions(false);
          }
        } catch (err) {
          console.error('Ошибка обратного геокодирования:', err);
        }
      });
    });

    return () => {
      if (mapRef.current) {
        mapRef.current.destroy();
        mapRef.current = null;
        placemarkRef.current = null;
      }
    };
  // ✅ mapContainerRef.current не реактивен, поэтому зависимость — сам ref-объект
  }, [mapContainerRef, placeMarker]);

  useEffect(() => {
    return () => {
      if (suggestTimerRef.current) clearTimeout(suggestTimerRef.current);
    };
  }, []);

  const fetchSuggestions = async (query) => {
    try {
      const url = `https://geocode-maps.yandex.ru/1.x/?apikey=${GEOCODER_API_KEY}&format=json&geocode=${encodeURIComponent(query)}&results=5&lang=ru_RU`;
      const response = await fetch(url);
      const data = await response.json();
      const items = [];
      data.response.GeoObjectCollection.featureMember.forEach((member) => {
        const geoObject = member.GeoObject;
        const point = geoObject.Point.pos.split(' ');
        const lon = parseFloat(point[0]);
        const lat = parseFloat(point[1]);
        items.push({
          display: geoObject.metaDataProperty.GeocoderMetaData.text,
          value: geoObject.metaDataProperty.GeocoderMetaData.text,
          coords: [lat, lon],
        });
      });
      setSuggestions(items);
      setShowSuggestions(items.length > 0);
    } catch (err) {
      console.error('Ошибка подсказок:', err);
      setSuggestions([]);
      setShowSuggestions(false);
    } finally {
      setSuggestLoading(false);
    }
  };

  const handleAddressChange = (e) => {
    const value = e.target.value;
    setAddress(value);
    if (errors.address) setErrors({ ...errors, address: '' });
    if (suggestTimerRef.current) clearTimeout(suggestTimerRef.current);
    if (!value.trim()) {
      setSuggestions([]);
      setShowSuggestions(false);
      return;
    }
    setSuggestLoading(true);
    suggestTimerRef.current = setTimeout(() => fetchSuggestions(value), 400);
  };

  const handleSuggestionClick = (suggestion) => {
    setAddress(suggestion.value);
    setCoords(suggestion.coords);
    setSuggestions([]);
    setShowSuggestions(false);
    placeMarker(suggestion.coords, suggestion.value);
    if (errors.address) setErrors({ ...errors, address: '' });
  };

  const validate = () => {
    const newErrors = {};
    if (!name.trim()) newErrors.name = 'Название компании обязательно';
    if (!description.trim()) newErrors.description = 'Описание компании обязательно';
    if (!address.trim()) newErrors.address = 'Адрес компании обязателен';
    if (!coords) newErrors.address = newErrors.address || 'Укажите точку на карте';
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validate()) return;
    setLoading(true);
    setMsg('');
    try {
      await api.post('/business/create', {
        name,
        description,
        latitude: coords[0],
        longitude: coords[1],
        addressText: address,
      });
      onSuccess();
      onClose();
    } catch (err) {
      setMsg(err.response?.data?.message || 'Ошибка создания');
    } finally {
      setLoading(false);
    }
  };

  const handleBlur = () => {
    setTimeout(() => setShowSuggestions(false), 200);
  };

  return (
    <div className={styles.overlay} onClick={onClose}>
      <div className={styles.modal} onClick={(e) => e.stopPropagation()}>
        <h2 className={styles.title}>Новая компания</h2>
        {msg && <div className={styles.message}>{msg}</div>}
        <form onSubmit={handleSubmit}>
          <Input
            label="Название компании"
            value={name}
            onChange={(e) => {
              setName(e.target.value);
              if (errors.name) setErrors({ ...errors, name: '' });
            }}
            required
            error={errors.name}
          />
          <Input
            label="Описание"
            value={description}
            onChange={(e) => {
              setDescription(e.target.value);
              if (errors.description) setErrors({ ...errors, description: '' });
            }}
            required
            error={errors.description}
          />

          <label className={styles.label}>Адрес</label>
          <div className={styles.autocompleteWrapper}>
            <input
              id="address-input"
              type="text"
              value={address}
              onChange={handleAddressChange}
              onFocus={() => { if (suggestions.length) setShowSuggestions(true); }}
              onBlur={handleBlur}
              placeholder="Начните вводить адрес или кликните по карте..."
              className={styles.input}
              required
              autoComplete="off"
            />
            {suggestLoading && <span className={styles.loadingHint}>Поиск...</span>}
            {showSuggestions && suggestions.length > 0 && (
              <ul className={styles.suggestionsList}>
                {suggestions.map((s, idx) => (
                  <li
                    key={idx}
                    className={styles.suggestionItem}
                    onMouseDown={(e) => e.preventDefault()}
                    onClick={() => handleSuggestionClick(s)}
                  >
                    {s.display}
                  </li>
                ))}
              </ul>
            )}
          </div>
          {errors.address && <span className={styles.errorText}>{errors.address}</span>}

          {/* ✅ Убран id, добавлен ref */}
          <div ref={mapContainerRef} className={styles.mapContainer}></div>
          <p className={styles.mapHint}>Кликните по карте, чтобы выбрать адрес</p>

          <div className={styles.buttonContainer}>
            <Button type="submit" disabled={loading}>
              {loading ? 'Создание...' : 'Создать'}
            </Button>
            <Button variant="secondary" onClick={onClose} type="button">
              Отмена
            </Button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default CreateBusinessModal;