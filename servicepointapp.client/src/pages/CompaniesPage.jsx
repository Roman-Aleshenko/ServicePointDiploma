import { useState, useEffect, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import { MapPin, Building2, ChevronRight, X } from 'lucide-react';
import Header from '../components/Header/Header';
import Sidebar from '../components/Sidebar/Sidebar';
import api from '../services/api';
import { useAuth } from '../context/AuthContext';
import styles from './CompaniesPage.module.css';

const GEOCODER_API_KEY = 'e31f4198-91f5-4411-9bb4-cc9c63e0b94d';

const CompaniesPage = () => {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [sidebarOpen, setSidebarOpen] = useState(false);

  const [businesses, setBusinesses] = useState([]);
  const [loading, setLoading] = useState(true);

  // City search state
  const [citySearch, setCitySearch] = useState('');
  const [cityCenter, setCityCenter] = useState(null); // [lat, lon] for map panning
  const [citySuggestions, setCitySuggestions] = useState([]);
  const [showCitySuggestions, setShowCitySuggestions] = useState(false);
  const [suggestLoading, setSuggestLoading] = useState(false);
  const suggestTimerRef = useRef(null);

  const mapContainerRef = useRef(null);
  const mapInstanceRef = useRef(null);

  useEffect(() => {
    api.get('/business/public')
      .then(r => setBusinesses(r.data))
      .catch(() => {})
      .finally(() => setLoading(false));
  }, []);

  // Cleanup suggest timer on unmount
  useEffect(() => {
    return () => { if (suggestTimerRef.current) clearTimeout(suggestTimerRef.current); };
  }, []);

  // Filter companies by city search text (first part before comma for geocoded suggestions)
  const cityFilterText = citySearch.includes(',')
    ? citySearch.split(',')[0].trim()
    : citySearch.trim();

  const filtered = cityFilterText
    ? businesses.filter(b =>
        b.addressText && b.addressText.toLowerCase().includes(cityFilterText.toLowerCase())
      )
    : businesses;

  // Init/update map whenever companies or city center changes
  useEffect(() => {
    const initMap = () => {
      if (!mapContainerRef.current || !window.ymaps) return;

      if (mapInstanceRef.current) {
        mapInstanceRef.current.destroy();
        mapInstanceRef.current = null;
      }

      window.ymaps.ready(() => {
        if (!mapContainerRef.current) return;

        const defaultCenter = [52.237, 21.017]; // Warsaw fallback
        const map = new window.ymaps.Map(mapContainerRef.current, {
          center: defaultCenter,
          zoom: 11,
          controls: ['zoomControl', 'fullscreenControl'],
        });
        mapInstanceRef.current = map;

        const valid = filtered.filter(b => b.latitude && b.longitude);

        valid.forEach(b => {
          const placemark = new window.ymaps.Placemark(
            [b.latitude, b.longitude],
            {
              balloonContentHeader: `<strong style="font-size:14px">${b.name}</strong>`,
              balloonContentBody: [
                b.addressText ? `<div style="color:#9B8E87;margin:4px 0">${b.addressText}</div>` : '',
                b.description ? `<div style="color:#9B8E87;font-size:12px;margin-bottom:8px">${b.description}</div>` : '',
                `<a href="/company/${b.id}" style="display:inline-block;background:#E7717D;color:#fff;border-radius:8px;padding:6px 14px;font-size:13px;font-weight:600;text-decoration:none;margin-top:4px">Открыть компанию →</a>`,
              ].join(''),
              hintContent: b.name,
            },
            { preset: 'islands#redDotIcon' }
          );
          map.geoObjects.add(placemark);
        });

        // Map center priority: searched city > single company > fit all companies
        if (cityCenter) {
          map.setCenter(cityCenter, 12);
        } else if (valid.length === 1) {
          map.setCenter([valid[0].latitude, valid[0].longitude], 14);
        } else if (valid.length > 1) {
          map.setBounds(map.geoObjects.getBounds(), { checkZoomRange: true, zoomMargin: 50 });
        }
      });
    };

    const timer = setTimeout(initMap, 120);
    return () => clearTimeout(timer);
  }, [filtered, cityCenter]);

  // Cleanup on unmount
  useEffect(() => {
    return () => {
      if (mapInstanceRef.current) {
        mapInstanceRef.current.destroy();
        mapInstanceRef.current = null;
      }
    };
  }, []);

  const fetchCitySuggestions = async (query) => {
    setSuggestLoading(true);
    try {
      const url = `https://geocode-maps.yandex.ru/1.x/?apikey=${GEOCODER_API_KEY}&format=json&geocode=${encodeURIComponent(query)}&results=5&lang=ru_RU`;
      const response = await fetch(url);
      const data = await response.json();
      const items = data.response.GeoObjectCollection.featureMember.map(member => {
        const point = member.GeoObject.Point.pos.split(' ');
        return {
          display: member.GeoObject.metaDataProperty.GeocoderMetaData.text,
          coords: [parseFloat(point[1]), parseFloat(point[0])], // [lat, lon]
        };
      });
      setCitySuggestions(items);
      setShowCitySuggestions(items.length > 0);
    } catch {
      setCitySuggestions([]);
      setShowCitySuggestions(false);
    } finally {
      setSuggestLoading(false);
    }
  };

  const handleCitySearchChange = (e) => {
    const value = e.target.value;
    setCitySearch(value);
    clearTimeout(suggestTimerRef.current);
    if (!value.trim()) {
      setCitySuggestions([]);
      setShowCitySuggestions(false);
      setCityCenter(null);
      return;
    }
    setSuggestLoading(true);
    suggestTimerRef.current = setTimeout(() => fetchCitySuggestions(value), 400);
  };

  const handleCitySuggestionClick = (suggestion) => {
    setCitySearch(suggestion.display);
    setCityCenter(suggestion.coords);
    setCitySuggestions([]);
    setShowCitySuggestions(false);
  };

  const handleCitySearchBlur = () => {
    setTimeout(() => setShowCitySuggestions(false), 200);
  };

  const clearCitySearch = () => {
    setCitySearch('');
    setCityCenter(null);
    setCitySuggestions([]);
    setShowCitySuggestions(false);
  };

  return (
    <div className={styles.page}>
      <Header onMenuToggle={() => setSidebarOpen(!sidebarOpen)} />
      <Sidebar open={sidebarOpen} onClose={() => setSidebarOpen(false)} />

      <main className={styles.main}>
        <div className={styles.layout}>

          {/* ─── Left panel: header + city search + cards ─── */}
          <div className={styles.leftPanel}>
            <div className={styles.panelHeader}>
              <h1 className={styles.pageTitle}>Компании</h1>

              {/* City / address search */}
              <div className={styles.citySearchWrap}>
                <input
                  type="text"
                  className={styles.citySearchInput}
                  placeholder="Поиск по городу или адресу..."
                  value={citySearch}
                  onChange={handleCitySearchChange}
                  onFocus={() => { if (citySuggestions.length > 0) setShowCitySuggestions(true); }}
                  onBlur={handleCitySearchBlur}
                  autoComplete="off"
                />
                {suggestLoading && <span className={styles.citySearchLoading}>Поиск...</span>}
                {citySearch && !suggestLoading && (
                  <button
                    type="button"
                    className={styles.cityClearBtn}
                    onClick={clearCitySearch}
                    title="Сбросить"
                  >
                    <X size={13} />
                  </button>
                )}
                {showCitySuggestions && citySuggestions.length > 0 && (
                  <ul className={styles.cityDropdown}>
                    {citySuggestions.map((s, i) => (
                      <li
                        key={i}
                        className={styles.cityDropdownItem}
                        onMouseDown={e => e.preventDefault()}
                        onClick={() => handleCitySuggestionClick(s)}
                      >
                        <MapPin size={12} strokeWidth={1.8} className={styles.cityDropdownPin} />
                        {s.display}
                      </li>
                    ))}
                  </ul>
                )}
              </div>

              <span className={styles.count}>
                {loading ? 'Загрузка...' : `${filtered.length} компани${filtered.length === 1 ? 'я' : filtered.length >= 2 && filtered.length <= 4 ? 'и' : 'й'}`}
              </span>
            </div>

            <div className={styles.cardList}>
              {loading ? (
                Array.from({ length: 4 }).map((_, i) => (
                  <div key={i} className={styles.skeletonCard} />
                ))
              ) : filtered.length === 0 ? (
                <div className={styles.empty}>
                  <Building2 size={40} strokeWidth={1.2} className={styles.emptyIcon} />
                  <p className={styles.emptyText}>
                    {citySearch
                      ? `В «${cityFilterText}» компаний не найдено`
                      : 'Компаний пока нет'}
                  </p>
                  {citySearch && (
                    <button className={styles.showAllBtn} onClick={clearCitySearch}>
                      Показать все компании
                    </button>
                  )}
                </div>
              ) : (
                filtered.map(b => (
                  <div
                    key={b.id}
                    className={styles.card}
                    onClick={() => navigate(`/company/${b.id}`)}
                    role="button"
                    tabIndex={0}
                    onKeyDown={e => e.key === 'Enter' && navigate(`/company/${b.id}`)}
                  >
                    <div className={styles.cardIcon}>
                      <Building2 size={22} strokeWidth={1.5} />
                    </div>
                    <div className={styles.cardBody}>
                      <h3 className={styles.cardName}>{b.name}</h3>
                      {b.description && (
                        <p className={styles.cardDesc}>{b.description}</p>
                      )}
                      {b.addressText && (
                        <div className={styles.cardAddress}>
                          <MapPin size={12} strokeWidth={1.8} />
                          {b.addressText}
                        </div>
                      )}
                    </div>
                    <ChevronRight size={18} strokeWidth={1.8} className={styles.cardArrow} />
                  </div>
                ))
              )}
            </div>
          </div>

          {/* ─── Right panel: always-visible map ─── */}
          <div className={styles.mapPanel}>
            <div ref={mapContainerRef} className={styles.mapContainer} />
          </div>
        </div>
      </main>
    </div>
  );
};

export default CompaniesPage;
