import { useState, useEffect, useCallback, useRef } from 'react';
import { useSearchParams, Link } from 'react-router-dom';
import { Heart, Clock, MapPin, Star, User, X, Map } from 'lucide-react';
import Header from '../components/Header/Header';
import Sidebar from '../components/Sidebar/Sidebar';
import api from '../services/api';
import { useAuth } from '../context/AuthContext';
import BookingModal from '../components/BookingModal/BookingModal';
import styles from './ServicesPage.module.css';

const StarRating = ({ rating, count }) => (
  <div className={styles.stars}>
    {[1, 2, 3, 4, 5].map(s => (
      <Star
        key={s}
        size={13}
        strokeWidth={1.5}
        className={s <= Math.round(rating) ? styles.starFilled : styles.starEmpty}
        fill={s <= Math.round(rating) ? 'currentColor' : 'none'}
      />
    ))}
    {rating > 0
      ? <span className={styles.ratingVal}>{rating.toFixed(1)}</span>
      : <span className={styles.ratingNew}>Новый</span>}
    {count > 0 && <span className={styles.ratingCount}>({count})</span>}
  </div>
);

const ServicesPage = () => {
  const { user } = useAuth();
  const [searchParams, setSearchParams] = useSearchParams();
  const [sidebarOpen, setSidebarOpen] = useState(false);

  const [services, setServices] = useState([]);
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(false);
  const [favoriteIds, setFavoriteIds] = useState(new Set());

  // Filters synced from URL + local state
  const [query, setQuery] = useState(searchParams.get('q') || '');
  const [categoryId, setCategoryId] = useState(searchParams.get('categoryId') || '');
  const [minPrice, setMinPrice] = useState('');
  const [maxPrice, setMaxPrice] = useState('');
  const [isRemote, setIsRemote] = useState('');
  const [cityFilter, setCityFilter] = useState(user?.city || '');
  const [availableCities, setAvailableCities] = useState([]);
  const [showCityDropdown, setShowCityDropdown] = useState(false);

  // Autocomplete
  const [suggestions, setSuggestions] = useState([]);
  const [suggestionsOpen, setSuggestionsOpen] = useState(false);
  const debounceRef = useRef(null);
  const searchWrapRef = useRef(null);

  // Map
  const [mapOpen, setMapOpen] = useState(false);
  const [businesses, setBusinesses] = useState([]);
  const mapContainerRef = useRef(null);
  const mapInstanceRef = useRef(null);

  // Booking
  const [bookingService, setBookingService] = useState(null);

  const buildBody = useCallback((overrides = {}) => {
    const q = overrides.query ?? query;
    const cat = overrides.categoryId ?? categoryId;
    const min = overrides.minPrice ?? minPrice;
    const max = overrides.maxPrice ?? maxPrice;
    const rem = overrides.isRemote ?? isRemote;
    const cf = overrides.cityFilter !== undefined ? overrides.cityFilter : cityFilter;
    return {
      query: q || null,
      categoryId: cat ? parseInt(cat) : null,
      minPrice: min ? parseFloat(min) : null,
      maxPrice: max ? parseFloat(max) : null,
      isRemote: rem === '' ? null : rem === 'true',
      city: cf || null,
    };
  }, [query, categoryId, minPrice, maxPrice, isRemote, cityFilter]);

  const fetchServices = useCallback(async (overrides = {}) => {
    setLoading(true);
    try {
      const { data } = await api.post('/services/Search', buildBody(overrides));
      setServices(data);
    } catch {
      setServices([]);
    } finally {
      setLoading(false);
    }
  }, [buildBody]);

  const fetchSuggestions = useCallback(async (q) => {
    if (!q.trim()) { setSuggestions([]); setSuggestionsOpen(false); return; }
    try {
      const city = user?.city || '';
      const { data } = await api.get(`/services/autocomplete?q=${encodeURIComponent(q)}${city ? `&city=${encodeURIComponent(city)}` : ''}`);
      setSuggestions(data);
      setSuggestionsOpen(data.length > 0);
    } catch {
      setSuggestions([]);
    }
  }, [user?.city]);

  // Load categories, favorites and available cities once
  useEffect(() => {
    api.get('/categories').then(r => setCategories(r.data)).catch(() => {});
    api.get('/favorites')
      .then(r => setFavoriteIds(new Set(r.data.map(f => f.serviceId))))
      .catch(() => {});
    api.get('/services/cities').then(r => setAvailableCities(r.data)).catch(() => {});
  }, []);

  // Re-fetch when URL params change
  useEffect(() => {
    const q = searchParams.get('q') || '';
    const cat = searchParams.get('categoryId') || '';
    setQuery(q);
    setCategoryId(cat);
    fetchServices({ query: q, categoryId: cat });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [searchParams]);

  // Close suggestions on outside click
  useEffect(() => {
    const handler = (e) => {
      if (searchWrapRef.current && !searchWrapRef.current.contains(e.target)) {
        setSuggestionsOpen(false);
      }
    };
    document.addEventListener('mousedown', handler);
    return () => document.removeEventListener('mousedown', handler);
  }, []);

  // Fetch businesses when map opens
  useEffect(() => {
    if (!mapOpen) {
      if (mapInstanceRef.current) {
        mapInstanceRef.current.destroy();
        mapInstanceRef.current = null;
      }
      setBusinesses([]);
      return;
    }
    api.get('/business/public').then(r => setBusinesses(r.data)).catch(() => {});
  }, [mapOpen]);

  // Init/update map when businesses load (after modal is open)
  useEffect(() => {
    if (!mapOpen || businesses.length === 0) return;

    const initMap = () => {
      if (!mapContainerRef.current) return;
      if (mapInstanceRef.current) {
        mapInstanceRef.current.destroy();
        mapInstanceRef.current = null;
      }
      window.ymaps.ready(() => {
        if (!mapContainerRef.current) return;
        const map = new window.ymaps.Map(mapContainerRef.current, {
          center: [55.75, 37.62],
          zoom: 10,
          controls: ['zoomControl', 'fullscreenControl'],
        });
        mapInstanceRef.current = map;

        businesses.forEach(b => {
          if (!b.latitude && !b.longitude) return;
          const placemark = new window.ymaps.Placemark(
            [b.latitude, b.longitude],
            {
              balloonContentHeader: `<strong>${b.name}</strong>`,
              balloonContentBody: [
                b.addressText ? `<div>${b.addressText}</div>` : '',
                b.description ? `<div style="color:#9B8E87;margin-top:4px">${b.description}</div>` : '',
              ].join(''),
              hintContent: b.name,
            },
            { preset: 'islands#redDotIcon' }
          );
          map.geoObjects.add(placemark);
        });

        const valid = businesses.filter(b => b.latitude && b.longitude);
        if (valid.length === 1) {
          map.setCenter([valid[0].latitude, valid[0].longitude], 14);
        } else if (valid.length > 1) {
          map.setBounds(map.geoObjects.getBounds(), { checkZoomRange: true, zoomMargin: 40 });
        }
      });
    };

    const timer = setTimeout(initMap, 100);
    return () => clearTimeout(timer);
  }, [mapOpen, businesses]);

  const handleSearchChange = (e) => {
    const val = e.target.value;
    setQuery(val);
    clearTimeout(debounceRef.current);
    debounceRef.current = setTimeout(() => fetchSuggestions(val), 280);
  };

  const handleSuggestionClick = (s) => {
    setQuery(s.title);
    setSuggestionsOpen(false);
    const params = { q: s.title };
    if (categoryId) params.categoryId = categoryId;
    setSearchParams(params);
    fetchServices({ query: s.title });
  };

  const applyFilters = (e) => {
    e?.preventDefault();
    setSuggestionsOpen(false);
    const params = {};
    if (query) params.q = query;
    if (categoryId) params.categoryId = categoryId;
    setSearchParams(params);
    fetchServices();
  };

  const resetFilters = () => {
    setQuery('');
    setCategoryId('');
    setMinPrice('');
    setMaxPrice('');
    setIsRemote('');
    const defaultCity = user?.city || '';
    setCityFilter(defaultCity);
    setSearchParams({});
    fetchServices({ query: '', categoryId: '', minPrice: '', maxPrice: '', isRemote: '', cityFilter: defaultCity });
  };

  const toggleFavorite = async (serviceId) => {
    const isFav = favoriteIds.has(serviceId);
    try {
      if (isFav) {
        await api.delete(`/favorites/${serviceId}`);
        setFavoriteIds(prev => { const s = new Set(prev); s.delete(serviceId); return s; });
      } else {
        await api.post(`/favorites/${serviceId}`);
        setFavoriteIds(prev => new Set([...prev, serviceId]));
      }
    } catch { /* ignore */ }
  };

  const selectCategory = (id) => {
    const newId = String(id);
    setCategoryId(newId);
    const params = {};
    if (query) params.q = query;
    if (id) params.categoryId = newId;
    setSearchParams(params);
    fetchServices({ categoryId: newId });
  };

  const selectFormat = (val) => {
    setIsRemote(val);
    fetchServices({ isRemote: val });
  };

  const handleCityInputChange = (e) => {
    setCityFilter(e.target.value);
    setShowCityDropdown(true);
  };

  const handleCitySelect = (city) => {
    setCityFilter(city);
    setShowCityDropdown(false);
    fetchServices({ cityFilter: city });
  };

  const clearCityFilter = () => {
    setCityFilter('');
    setShowCityDropdown(false);
    fetchServices({ cityFilter: '' });
  };

  const cityDropdownOptions = availableCities.filter(c =>
    c.toLowerCase().includes(cityFilter.toLowerCase())
  );

  const activeCategoryName = categories.find(c => String(c.id) === categoryId)?.name;

  return (
    <div className={styles.page}>
      <Header onMenuToggle={() => setSidebarOpen(!sidebarOpen)} />
      <Sidebar open={sidebarOpen} onClose={() => setSidebarOpen(false)} />

      <main className={styles.main}>
        <div className={styles.container}>

          {/* ─── Top search bar ─── */}
          <form className={styles.topSearch} onSubmit={applyFilters}>
            <div className={styles.topSearchInner} ref={searchWrapRef}>
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#C2B9B0" strokeWidth="2.2" className={styles.topSearchIcon}>
                <circle cx="11" cy="11" r="8"/><path d="M21 21l-4.35-4.35"/>
              </svg>
              <input
                className={styles.topSearchInput}
                placeholder="Поиск услуг..."
                value={query}
                onChange={handleSearchChange}
                onFocus={() => suggestions.length > 0 && setSuggestionsOpen(true)}
                autoComplete="off"
              />
              {query && (
                <button type="button" className={styles.clearBtn} onClick={() => { setQuery(''); setSuggestions([]); setSuggestionsOpen(false); }}>
                  <X size={15} />
                </button>
              )}
              {suggestionsOpen && suggestions.length > 0 && (
                <ul className={styles.suggestionsList}>
                  {suggestions.map(s => (
                    <li
                      key={s.id}
                      className={styles.suggestionItem}
                      onMouseDown={() => handleSuggestionClick(s)}
                    >
                      <div className={styles.suggestionTitle}>{s.title}</div>
                      <div className={styles.suggestionMeta}>
                        <span>{s.performerName}</span>
                        {s.performerCity && <span className={styles.suggestionCity}>{s.performerCity}</span>}
                        {s.isRemote && <span className={styles.suggestionRemote}>Выездной</span>}
                      </div>
                    </li>
                  ))}
                </ul>
              )}
            </div>
            <button type="submit" className={styles.searchBtn}>Найти</button>
          </form>

          {/* Breadcrumb / active category */}
          {(activeCategoryName || query) && (
            <div className={styles.breadcrumb}>
              <Link to="/services" className={styles.breadcrumbLink}>Все услуги</Link>
              {activeCategoryName && <><span> › </span><span>{activeCategoryName}</span></>}
              {query && <><span> › </span><span>«{query}»</span></>}
            </div>
          )}

          <div className={styles.layout}>

            {/* ─── Filter panel ─── */}
            <aside className={styles.filterPanel}>
              <div className={styles.filterHeader}>
                <span className={styles.filterTitle}>Фильтры</span>
              </div>

              {/* City search */}
              <div className={styles.filterSection}>
                <span className={styles.filterLabel}>Город</span>
                <div className={styles.citySearchWrap}>
                  <input
                    type="text"
                    className={styles.citySearchInput}
                    placeholder="Все города"
                    value={cityFilter}
                    onChange={handleCityInputChange}
                    onFocus={() => setShowCityDropdown(true)}
                    onBlur={() => setTimeout(() => setShowCityDropdown(false), 180)}
                    autoComplete="off"
                  />
                  {cityFilter && (
                    <button
                      type="button"
                      className={styles.cityClearBtn}
                      onClick={clearCityFilter}
                      title="Показать все города"
                    >✕</button>
                  )}
                  {showCityDropdown && cityDropdownOptions.length > 0 && (
                    <ul className={styles.cityDropdown}>
                      {cityDropdownOptions.map(c => (
                        <li
                          key={c}
                          className={`${styles.cityDropdownItem} ${c === cityFilter ? styles.cityDropdownItemActive : ''}`}
                          onMouseDown={e => e.preventDefault()}
                          onClick={() => handleCitySelect(c)}
                        >
                          {c}
                        </li>
                      ))}
                    </ul>
                  )}
                </div>
              </div>

              {/* Category */}
              <div className={styles.filterSection}>
                <span className={styles.filterLabel}>Категория</span>
                <div className={styles.catOptions}>
                  <button
                    type="button"
                    className={`${styles.catOption} ${categoryId === '' ? styles.catOptionActive : ''}`}
                    onClick={() => selectCategory('')}
                  >Все</button>
                  {categories.map(cat => (
                    <button
                      key={cat.id}
                      type="button"
                      className={`${styles.catOption} ${String(cat.id) === categoryId ? styles.catOptionActive : ''}`}
                      onClick={() => selectCategory(cat.id)}
                    >
                      {cat.name}
                    </button>
                  ))}
                </div>
              </div>

              {/* Price */}
              <div className={styles.filterSection}>
                <span className={styles.filterLabel}>Цена</span>
                <div className={styles.priceRow}>
                  <input
                    type="number"
                    className={styles.priceInput}
                    placeholder="от"
                    value={minPrice}
                    min={0}
                    onChange={e => setMinPrice(e.target.value)}
                  />
                  <span className={styles.priceDash}>—</span>
                  <input
                    type="number"
                    className={styles.priceInput}
                    placeholder="до"
                    value={maxPrice}
                    min={0}
                    onChange={e => setMaxPrice(e.target.value)}
                  />
                </div>
              </div>

              {/* Remote/Onsite */}
              <div className={styles.filterSection}>
                <span className={styles.filterLabel}>Формат</span>
                <div className={styles.formatOptions}>
                  {[['', 'Любой'], ['false', 'Стационарный'], ['true', 'Выездной']].map(([val, label]) => (
                    <button
                      key={val}
                      type="button"
                      className={`${styles.formatBtn} ${isRemote === val ? styles.formatBtnActive : ''}`}
                      onClick={() => selectFormat(val)}
                    >
                      {label}
                    </button>
                  ))}
                </div>
              </div>

              <div className={styles.filterActions}>
                <button type="button" className={styles.applyBtn} onClick={applyFilters}>Применить</button>
                <button type="button" className={styles.resetBtn} onClick={resetFilters}>Сбросить</button>
              </div>

              <button
                type="button"
                className={styles.mapBtn}
                onClick={() => setMapOpen(true)}
              >
                <Map size={15} />
                Показать на карте
              </button>
            </aside>

            {/* ─── Results ─── */}
            <div className={styles.results}>
              <div className={styles.resultsHeader}>
                <span className={styles.resultsCount}>
                  {loading ? 'Загрузка...' : `${services.length} услуг${services.length === 1 ? 'а' : services.length >= 2 && services.length <= 4 ? 'и' : ''}`}
                </span>
              </div>

              {loading ? (
                <div className={styles.loadingGrid}>
                  {Array.from({ length: 6 }).map((_, i) => (
                    <div key={i} className={styles.skeletonCard} />
                  ))}
                </div>
              ) : services.length === 0 ? (
                <div className={styles.empty}>
                  <p className={styles.emptyTitle}>Ничего не найдено</p>
                  <p className={styles.emptyText}>Попробуйте изменить фильтры или поисковый запрос</p>
                  <button className={styles.resetLink} onClick={resetFilters}>Сбросить все фильтры</button>
                </div>
              ) : (
                <div className={styles.grid}>
                  {services.map(s => (
                    <div
                      key={s.id}
                      className={styles.card}
                      onClick={() => setBookingService(s)}
                      style={{ cursor: 'pointer' }}
                    >
                      <div className={styles.cardTop}>
                        <div className={styles.cardTitles}>
                          <h3 className={styles.cardTitle}>{s.title}</h3>
                          {s.categoryName && (
                            <span className={styles.cardCategory}>{s.categoryName}</span>
                          )}
                        </div>
                        <div className={styles.cardRight}>
                          <span className={styles.cardPrice}>
                            {s.price.toLocaleString('ru-RU')} {s.currency}
                          </span>
                          <button
                            className={`${styles.heartBtn} ${favoriteIds.has(s.id) ? styles.heartBtnActive : ''}`}
                            onClick={e => { e.stopPropagation(); toggleFavorite(s.id); }}
                            title={favoriteIds.has(s.id) ? 'Убрать из избранного' : 'В избранное'}
                          >
                            <Heart
                              size={18}
                              strokeWidth={1.8}
                              fill={favoriteIds.has(s.id) ? 'currentColor' : 'none'}
                            />
                          </button>
                        </div>
                      </div>

                      {s.description && (
                        <p className={styles.cardDesc}>{s.description}</p>
                      )}

                      <div className={styles.cardMeta}>
                        <span className={styles.metaItem}>
                          <Clock size={13} strokeWidth={1.8} />
                          {s.durationMinutes} мин
                        </span>
                        {s.performerCity && (
                          <span className={styles.metaItem}>
                            <MapPin size={13} strokeWidth={1.8} />
                            {s.performerCity}
                          </span>
                        )}
                        {s.isRemote && (
                          <span className={styles.remoteBadge}>Выездной</span>
                        )}
                      </div>

                      <div className={styles.cardFooter}>
                        <div className={styles.performerInfo}>
                          <User size={14} strokeWidth={1.8} className={styles.performerIcon} />
                          <span className={styles.performerName}>{s.performerName}</span>
                          <StarRating rating={s.performerRating} count={s.performerRatingCount} />
                        </div>
                        <div style={{ display: 'flex', gap: 8 }}>
                          <Link
                            to={`/performer/${s.performerId}`}
                            className={styles.profileBtn}
                            onClick={e => e.stopPropagation()}
                          >
                            Профиль
                          </Link>
                          <button
                            className={styles.profileBtn}
                            style={{ background: '#E7717D', color: '#fff', border: 'none', cursor: 'pointer' }}
                            onClick={e => { e.stopPropagation(); setBookingService(s); }}
                          >
                            Записаться
                          </button>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>
        </div>
      </main>

      {/* ─── Booking modal ─── */}
      {bookingService && (
        <BookingModal
          service={bookingService}
          performer={null}
          business={null}
          onClose={() => setBookingService(null)}
        />
      )}

      {/* ─── Map modal ─── */}
      {mapOpen && (
        <div className={styles.mapOverlay} onClick={() => setMapOpen(false)}>
          <div className={styles.mapModal} onClick={e => e.stopPropagation()}>
            <div className={styles.mapModalHeader}>
              <h3 className={styles.mapModalTitle}>Компании на карте</h3>
              <button className={styles.mapModalClose} onClick={() => setMapOpen(false)}>
                <X size={18} />
              </button>
            </div>
            <div ref={mapContainerRef} className={styles.mapContainer} />
          </div>
        </div>
      )}
    </div>
  );
};

export default ServicesPage;
