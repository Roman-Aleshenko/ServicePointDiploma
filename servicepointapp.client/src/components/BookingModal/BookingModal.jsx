import { useState, useEffect, useRef, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import { X, MapPin, Calendar, Clock, CheckCircle, ChevronLeft, ChevronRight, MessageCircle, Navigation } from 'lucide-react';
import api from '../../services/api';
import styles from './BookingModal.module.css';

const MONTHS_RU = [
  'Январь', 'Февраль', 'Март', 'Апрель', 'Май', 'Июнь',
  'Июль', 'Август', 'Сентябрь', 'Октябрь', 'Ноябрь', 'Декабрь',
];
const DAYS_RU = ['Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб', 'Вс'];

const GEOCODER_API_KEY = 'e31f4198-91f5-4411-9bb4-cc9c63e0b94d';
const DEFAULT_CENTER = [55.75, 37.62]; // Москва

// step: 'address' | 'calendar' | 'slots' | 'confirm' | 'success'

const BookingModal = ({ service, performer, business, onClose }) => {
  const navigate = useNavigate();
  const isRemote = service?.isRemote;

  const [step, setStep] = useState(isRemote ? 'address' : 'calendar');

  // Geolocation permission
  // 'asking' | 'granted' | 'denied'
  const [geoPermission, setGeoPermission] = useState(isRemote ? 'asking' : 'denied');
  const [geoLoading, setGeoLoading] = useState(false);

  // Address / map state (only for remote services)
  const [addressText, setAddressText] = useState('');
  const [coords, setCoords] = useState(null); // { lat, lng }
  const mapContainerRef = useRef(null);
  const mapInstanceRef = useRef(null);
  const placemarkRef = useRef(null);
  const mapCenterRef = useRef(DEFAULT_CENTER);

  // Autocomplete
  const [suggestions, setSuggestions] = useState([]);
  const [showSuggestions, setShowSuggestions] = useState(false);
  const [suggestLoading, setSuggestLoading] = useState(false);
  const suggestTimerRef = useRef(null);

  // Calendar state
  const today = new Date();
  const [calYear, setCalYear] = useState(today.getFullYear());
  const [calMonth, setCalMonth] = useState(today.getMonth());
  const [selectedDay, setSelectedDay] = useState(null);

  // Slots state
  const [slots, setSlots] = useState([]);
  const [loadingSlots, setLoadingSlots] = useState(false);
  const [selectedSlot, setSelectedSlot] = useState(null);
  const [slotsError, setSlotsError] = useState('');

  // Booking state
  const [booking, setBooking] = useState(false);
  const [bookingError, setBookingError] = useState('');
  const [createdOrderId, setCreatedOrderId] = useState(null);

  // ─── Geolocation request ─────────────────────────────────────────
  const requestGeolocation = () => {
    if (!navigator.geolocation) {
      setGeoPermission('denied');
      return;
    }
    setGeoLoading(true);
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        mapCenterRef.current = [pos.coords.latitude, pos.coords.longitude];
        setGeoPermission('granted');
        setGeoLoading(false);
      },
      () => {
        setGeoPermission('denied');
        setGeoLoading(false);
      },
      { timeout: 8000 }
    );
  };

  const denyGeolocation = () => {
    mapCenterRef.current = DEFAULT_CENTER;
    setGeoPermission('denied');
  };

  // ─── Marker helper ───────────────────────────────────────────────
  const placeMarker = (map, coord) => {
    if (placemarkRef.current) {
      placemarkRef.current.geometry.setCoordinates(coord);
    } else {
      placemarkRef.current = new window.ymaps.Placemark(
        coord,
        {},
        { preset: 'islands#redDotIcon', draggable: false }
      );
      map.geoObjects.add(placemarkRef.current);
    }
    map.panTo(coord, { flying: true, duration: 300, zoom: 16 });
  };

  // ─── Map init (only for remote services, after permission decision) ──
  const initMap = useCallback(() => {
    if (!mapContainerRef.current || !window.ymaps) return;
    if (mapInstanceRef.current) return;

    window.ymaps.ready(() => {
      if (!mapContainerRef.current) return;

      const map = new window.ymaps.Map(mapContainerRef.current, {
        center: mapCenterRef.current,
        zoom: 12,
        controls: ['zoomControl'],
      });
      mapInstanceRef.current = map;

      map.events.add('click', async (e) => {
        const coord = e.get('coords');
        placeMarker(map, coord);
        setCoords({ lat: coord[0], lng: coord[1] });

        try {
          const [lat, lon] = coord;
          const url = `https://geocode-maps.yandex.ru/1.x/?apikey=${GEOCODER_API_KEY}&format=json&geocode=${lon},${lat}&results=1&lang=ru_RU`;
          const res = await fetch(url);
          const data = await res.json();
          const members = data.response.GeoObjectCollection.featureMember;
          if (members.length > 0) {
            const addr = members[0].GeoObject.metaDataProperty.GeocoderMetaData.text;
            setAddressText(addr);
          }
        } catch { /* ignore */ }
      });

      // If user granted location — place a hint marker at their position
      if (geoPermission === 'granted') {
        const userCoord = mapCenterRef.current;
        const hint = new window.ymaps.Placemark(
          userCoord,
          { hintContent: 'Ваше местоположение' },
          { preset: 'islands#blueCircleDotIcon' }
        );
        map.geoObjects.add(hint);
      }
    });
  }, [geoPermission]);

  useEffect(() => {
    if (!isRemote || step !== 'address') return;
    if (geoPermission === 'asking') return;

    const timer = setTimeout(initMap, 100);
    return () => clearTimeout(timer);
  }, [isRemote, step, geoPermission, initMap]);

  // cleanup map on unmount
  useEffect(() => {
    return () => {
      if (suggestTimerRef.current) clearTimeout(suggestTimerRef.current);
      if (mapInstanceRef.current) {
        mapInstanceRef.current.destroy();
        mapInstanceRef.current = null;
      }
    };
  }, []);

  // ─── Address autocomplete ────────────────────────────────────────
  const fetchSuggestions = async (query) => {
    try {
      const url = `https://geocode-maps.yandex.ru/1.x/?apikey=${GEOCODER_API_KEY}&format=json&geocode=${encodeURIComponent(query)}&results=5&lang=ru_RU`;
      const res = await fetch(url);
      const data = await res.json();
      const items = [];
      data.response.GeoObjectCollection.featureMember.forEach((member) => {
        const geo = member.GeoObject;
        const [lon, lat] = geo.Point.pos.split(' ').map(parseFloat);
        items.push({
          display: geo.metaDataProperty.GeocoderMetaData.text,
          coords: [lat, lon],
        });
      });
      setSuggestions(items);
      setShowSuggestions(items.length > 0);
    } catch {
      setSuggestions([]);
      setShowSuggestions(false);
    } finally {
      setSuggestLoading(false);
    }
  };

  const handleAddressChange = (e) => {
    const value = e.target.value;
    setAddressText(value);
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
    setAddressText(suggestion.display);
    setCoords({ lat: suggestion.coords[0], lng: suggestion.coords[1] });
    setSuggestions([]);
    setShowSuggestions(false);
    if (mapInstanceRef.current) {
      placeMarker(mapInstanceRef.current, suggestion.coords);
    }
  };

  const handleAddressBlur = () => {
    setTimeout(() => setShowSuggestions(false), 180);
  };

  // ─── Calendar helpers ────────────────────────────────────────────
  const getDaysInMonth = (year, month) => new Date(year, month + 1, 0).getDate();
  const getFirstDayOfWeek = (year, month) => {
    const d = new Date(year, month, 1).getDay();
    return (d + 6) % 7;
  };

  const prevMonth = () => {
    if (calMonth === 0) { setCalYear(y => y - 1); setCalMonth(11); }
    else setCalMonth(m => m - 1);
    setSelectedDay(null);
    setSlots([]);
  };
  const nextMonth = () => {
    if (calMonth === 11) { setCalYear(y => y + 1); setCalMonth(0); }
    else setCalMonth(m => m + 1);
    setSelectedDay(null);
    setSlots([]);
  };

  const isPast = (day) => {
    const d = new Date(calYear, calMonth, day);
    const t = new Date(today.getFullYear(), today.getMonth(), today.getDate());
    return d < t;
  };

  // ─── Load slots ──────────────────────────────────────────────────
  const loadSlots = useCallback(async (day) => {
    setSelectedDay(day);
    setSelectedSlot(null);
    setSlots([]);
    setSlotsError('');
    setLoadingSlots(true);

    const dateStr = new Date(Date.UTC(calYear, calMonth, day)).toISOString();
    const performerId = performer?.id || service?.performerId;

    try {
      const body = {
        serviceIds: [service.id],
        date: dateStr,
        performerId: performerId || null,
        latitude: isRemote ? coords?.lat : null,
        longitude: isRemote ? coords?.lng : null,
      };
      const res = await api.post('/orders/available-slots', body);
      setSlots(res.data);
      if (res.data.length === 0) setSlotsError('На этот день нет свободных слотов');
      setStep('slots');
    } catch {
      setSlotsError('Не удалось загрузить слоты');
      setStep('slots');
    } finally {
      setLoadingSlots(false);
    }
  }, [calYear, calMonth, service, performer, coords, isRemote]);

  // ─── Create order ────────────────────────────────────────────────
  const createOrder = async () => {
    setBooking(true);
    setBookingError('');
    const performerId = performer?.id || service?.performerId;
    try {
      const body = {
        serviceIds: [service.id],
        startTime: selectedSlot.start,
        performerId: performerId || null,
        addressText: isRemote ? (addressText || null) : (business?.addressText || service?.businessAddressText || null),
        latitude: isRemote ? (coords?.lat || null) : null,
        longitude: isRemote ? (coords?.lng || null) : null,
      };
      const res = await api.post('/orders/create', body);
      setCreatedOrderId(res.data?.id ?? null);
      setStep('success');
    } catch (err) {
      setBookingError(err.response?.data?.message || err.response?.data || 'Ошибка создания заказа');
    } finally {
      setBooking(false);
    }
  };

  // ─── Helpers ─────────────────────────────────────────────────────
  const formatTime = (iso) => {
    const d = new Date(iso);
    return `${String(d.getUTCHours()).padStart(2, '0')}:${String(d.getUTCMinutes()).padStart(2, '0')}`;
  };

  const formatDate = (year, month, day) => {
    const d = new Date(year, month, day);
    return d.toLocaleDateString('ru-RU', { day: 'numeric', month: 'long', year: 'numeric' });
  };

  // ─── Build calendar grid ─────────────────────────────────────────
  const daysInMonth = getDaysInMonth(calYear, calMonth);
  const firstDow = getFirstDayOfWeek(calYear, calMonth);
  const calCells = [];
  for (let i = 0; i < firstDow; i++) calCells.push(null);
  for (let d = 1; d <= daysInMonth; d++) calCells.push(d);

  // ─── Render ──────────────────────────────────────────────────────
  return (
    <div className={styles.overlay} onClick={onClose}>
      <div className={styles.modal} onClick={e => e.stopPropagation()}>

        {/* Header */}
        <div className={styles.header}>
          <div className={styles.headerInfo}>
            <span className={styles.headerTitle}>{service?.title}</span>
            <span className={styles.headerPrice}>
              {service?.price?.toLocaleString('ru-RU')} {service?.currency}
            </span>
          </div>
          <button className={styles.closeBtn} onClick={onClose}>
            <X size={20} />
          </button>
        </div>

        {/* Step indicators */}
        <div className={styles.steps}>
          {isRemote && (
            <div className={`${styles.stepDot} ${step === 'address' ? styles.stepActive : (step !== 'address' ? styles.stepDone : '')}`}>
              <MapPin size={14} />
              <span>Адрес</span>
            </div>
          )}
          <div className={`${styles.stepDot} ${step === 'calendar' ? styles.stepActive : (['slots', 'confirm', 'success'].includes(step) ? styles.stepDone : '')}`}>
            <Calendar size={14} />
            <span>Дата</span>
          </div>
          <div className={`${styles.stepDot} ${step === 'slots' ? styles.stepActive : (['confirm', 'success'].includes(step) ? styles.stepDone : '')}`}>
            <Clock size={14} />
            <span>Время</span>
          </div>
          <div className={`${styles.stepDot} ${step === 'confirm' ? styles.stepActive : (step === 'success' ? styles.stepDone : '')}`}>
            <CheckCircle size={14} />
            <span>Подтверждение</span>
          </div>
        </div>

        <div className={styles.body}>

          {/* ── STEP: address (only remote) ─────────────────────── */}
          {step === 'address' && (
            <div className={styles.addressStep}>

              {/* Geolocation permission modal */}
              {geoPermission === 'asking' && (
                <div className={styles.geoPermissionBox}>
                  <div className={styles.geoPermissionIcon}>
                    <Navigation size={28} />
                  </div>
                  <div className={styles.geoPermissionContent}>
                    <p className={styles.geoPermissionTitle}>Разрешить определение местоположения?</p>
                    <p className={styles.geoPermissionDesc}>
                      Ваше местоположение используется только для центрирования карты и упрощения выбора адреса.
                      Оно не сохраняется и не передаётся третьим лицам.
                    </p>
                    <p className={styles.geoPermissionNote}>
                      Определение происходит через встроенный геолокатор браузера (GPS / Wi-Fi / IP).
                      Сервис бесплатный и встроен в браузер — никаких дополнительных разрешений не требуется.
                    </p>
                  </div>
                  <div className={styles.geoPermissionActions}>
                    <button
                      className={styles.geoAllowBtn}
                      onClick={requestGeolocation}
                      disabled={geoLoading}
                    >
                      {geoLoading ? 'Определяем...' : 'Разрешить'}
                    </button>
                    <button
                      className={styles.geoDenyBtn}
                      onClick={denyGeolocation}
                      disabled={geoLoading}
                    >
                      Отклонить
                    </button>
                  </div>
                </div>
              )}

              {/* Map + address input (shown after permission decision) */}
              {geoPermission !== 'asking' && (
                <>
                  <p className={styles.stepDesc}>
                    Укажите адрес, по которому мастер должен приехать.
                    Начните вводить адрес — появятся подсказки, или кликните на карту.
                  </p>

                  <div className={styles.addressInputRow}>
                    <div className={styles.addressAutocompleteWrap}>
                      <div className={styles.addressInputWrap}>
                        <MapPin size={15} className={styles.addressIcon} />
                        <input
                          className={styles.addressInput}
                          type="text"
                          placeholder="Введите адрес..."
                          value={addressText}
                          onChange={handleAddressChange}
                          onFocus={() => { if (suggestions.length) setShowSuggestions(true); }}
                          onBlur={handleAddressBlur}
                          autoComplete="off"
                        />
                        {suggestLoading && <span className={styles.suggestSpinner} />}
                      </div>
                      {showSuggestions && suggestions.length > 0 && (
                        <ul className={styles.suggestionsList}>
                          {suggestions.map((s, idx) => (
                            <li
                              key={idx}
                              className={styles.suggestionItem}
                              onMouseDown={e => e.preventDefault()}
                              onClick={() => handleSuggestionClick(s)}
                            >
                              <MapPin size={12} style={{ flexShrink: 0, color: '#E7717D' }} />
                              {s.display}
                            </li>
                          ))}
                        </ul>
                      )}
                    </div>
                  </div>

                  <div ref={mapContainerRef} className={styles.addressMap} />

                  {geoPermission === 'granted' && !coords && (
                    <div className={styles.geoGrantedHint}>
                      <Navigation size={13} style={{ color: '#4CAF50' }} />
                      Карта отцентрирована по вашему местоположению. Кликните, чтобы выбрать адрес.
                    </div>
                  )}

                  {coords && (
                    <div className={styles.coordsHint}>
                      <CheckCircle size={14} style={{ color: '#4CAF50' }} />
                      Адрес выбран
                    </div>
                  )}

                  <div className={styles.stepActions}>
                    <button
                      className={styles.nextBtn}
                      disabled={!addressText.trim()}
                      onClick={() => setStep('calendar')}
                    >
                      Выбрать дату →
                    </button>
                  </div>
                </>
              )}
            </div>
          )}

          {/* ── STEP: calendar ──────────────────────────────────── */}
          {step === 'calendar' && (
            <div className={styles.calendarStep}>
              {!isRemote && (business?.addressText || service?.businessAddressText) && (
                <div className={styles.locationNote}>
                  <MapPin size={14} />
                  Адрес выполнения: <strong>{business?.addressText || service?.businessAddressText}</strong>
                </div>
              )}

              <div className={styles.calNav}>
                <button className={styles.calNavBtn} onClick={prevMonth}>
                  <ChevronLeft size={18} />
                </button>
                <span className={styles.calMonthLabel}>
                  {MONTHS_RU[calMonth]} {calYear}
                </span>
                <button className={styles.calNavBtn} onClick={nextMonth}>
                  <ChevronRight size={18} />
                </button>
              </div>

              <div className={styles.calGrid}>
                {DAYS_RU.map(d => (
                  <div key={d} className={styles.calDayName}>{d}</div>
                ))}
                {calCells.map((day, i) => (
                  <div
                    key={i}
                    className={[
                      styles.calCell,
                      day === null ? styles.calCellEmpty : '',
                      day && isPast(day) ? styles.calCellPast : '',
                      day && !isPast(day) ? styles.calCellActive : '',
                      day !== null && day === selectedDay ? styles.calCellSelected : '',
                    ].join(' ')}
                    onClick={() => {
                      if (!day || isPast(day)) return;
                      loadSlots(day);
                    }}
                  >
                    {day}
                  </div>
                ))}
              </div>

              {isRemote && (
                <button className={styles.backBtn} onClick={() => setStep('address')}>
                  ← Изменить адрес
                </button>
              )}
            </div>
          )}

          {/* ── STEP: slots ─────────────────────────────────────── */}
          {step === 'slots' && (
            <div className={styles.slotsStep}>
              <div className={styles.slotsHeader}>
                <span className={styles.slotsDate}>
                  {selectedDay && formatDate(calYear, calMonth, selectedDay)}
                </span>
                <button className={styles.backBtn} onClick={() => setStep('calendar')}>
                  ← Другой день
                </button>
              </div>

              {loadingSlots ? (
                <div className={styles.slotsLoading}>
                  <div className={styles.spinner} />
                  Загружаем доступное время...
                </div>
              ) : slotsError ? (
                <div className={styles.slotsError}>{slotsError}</div>
              ) : (
                <div className={styles.slotGrid}>
                  {slots.map((slot, i) => (
                    <button
                      key={i}
                      className={`${styles.slotBtn} ${selectedSlot === slot ? styles.slotBtnSelected : ''}`}
                      onClick={() => { setSelectedSlot(slot); setStep('confirm'); }}
                    >
                      {formatTime(slot.start)} – {formatTime(slot.end)}
                    </button>
                  ))}
                </div>
              )}
            </div>
          )}

          {/* ── STEP: confirm ───────────────────────────────────── */}
          {step === 'confirm' && selectedSlot && (
            <div className={styles.confirmStep}>
              <h3 className={styles.confirmTitle}>Подтверждение записи</h3>

              <div className={styles.confirmCard}>
                <div className={styles.confirmRow}>
                  <span className={styles.confirmLabel}>Услуга</span>
                  <span className={styles.confirmValue}>{service.title}</span>
                </div>
                <div className={styles.confirmRow}>
                  <span className={styles.confirmLabel}>Мастер</span>
                  <span className={styles.confirmValue}>{performer?.name || service.performerName}</span>
                </div>
                <div className={styles.confirmRow}>
                  <span className={styles.confirmLabel}>Дата и время</span>
                  <span className={styles.confirmValue}>
                    {selectedDay && formatDate(calYear, calMonth, selectedDay)},{' '}
                    {formatTime(selectedSlot.start)} – {formatTime(selectedSlot.end)}
                  </span>
                </div>
                <div className={styles.confirmRow}>
                  <span className={styles.confirmLabel}>Длительность</span>
                  <span className={styles.confirmValue}>{service.durationMinutes} мин</span>
                </div>
                <div className={styles.confirmRow}>
                  <span className={styles.confirmLabel}>Адрес</span>
                  <span className={styles.confirmValue}>
                    {isRemote
                      ? (addressText || 'Адрес не указан')
                      : (business?.addressText || service?.businessAddressText || 'Адрес компании')}
                  </span>
                </div>
                <div className={`${styles.confirmRow} ${styles.confirmRowTotal}`}>
                  <span className={styles.confirmLabel}>Стоимость</span>
                  <span className={styles.confirmTotal}>
                    {service.price?.toLocaleString('ru-RU')} {service.currency}
                  </span>
                </div>
              </div>

              {bookingError && (
                <div className={styles.bookingError}>{bookingError}</div>
              )}

              <div className={styles.confirmActions}>
                <button className={styles.backBtn} onClick={() => setStep('slots')}>
                  ← Изменить время
                </button>
                <button
                  className={styles.confirmBtn}
                  onClick={createOrder}
                  disabled={booking}
                >
                  {booking ? 'Оформляем...' : 'Записаться ✓'}
                </button>
              </div>
            </div>
          )}

          {/* ── STEP: success ───────────────────────────────────── */}
          {step === 'success' && (
            <div className={styles.successStep}>
              <div className={styles.successIcon}>
                <CheckCircle size={56} strokeWidth={1.5} />
              </div>
              <h3 className={styles.successTitle}>Запись оформлена!</h3>
              <p className={styles.successText}>
                Вы записаны на{' '}
                <strong>
                  {selectedDay && formatDate(calYear, calMonth, selectedDay)},{' '}
                  {selectedSlot && formatTime(selectedSlot.start)}
                </strong>
                . Посмотреть запись можно в разделе <strong>«Мои заказы»</strong>.
                {' '}Подтверждение отправлено на вашу почту.
              </p>
              <div style={{ display: 'flex', gap: 10, flexWrap: 'wrap', justifyContent: 'center' }}>
                <button className={styles.confirmBtn} onClick={onClose}>
                  Отлично!
                </button>
                {createdOrderId && (
                  <button
                    className={styles.confirmBtn}
                    style={{ background: '#6B8E6B', display: 'flex', alignItems: 'center', gap: 6 }}
                    onClick={() => { onClose(); navigate(`/chat?orderId=${createdOrderId}`); }}
                  >
                    <MessageCircle size={16} />
                    Открыть чат
                  </button>
                )}
              </div>
            </div>
          )}

        </div>
      </div>
    </div>
  );
};

export default BookingModal;
