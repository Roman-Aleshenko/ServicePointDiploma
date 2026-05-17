import { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import { MapPin, Clock, Star, User, ChevronDown, ChevronUp, Building2 } from 'lucide-react';
import Header from '../components/Header/Header';
import Sidebar from '../components/Sidebar/Sidebar';
import api from '../services/api';
import BookingModal from '../components/BookingModal/BookingModal';
import styles from './CompanyPage.module.css';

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

const CompanyPage = () => {
  const { businessId } = useParams();
  const [sidebarOpen, setSidebarOpen] = useState(false);

  const [business, setBusiness] = useState(null);
  const [performers, setPerformers] = useState([]);
  const [services, setServices] = useState([]);
  const [loading, setLoading] = useState(true);

  // performer → services mapping
  const [performerServices, setPerformerServices] = useState({});
  const [expandedPerformer, setExpandedPerformer] = useState(null);
  const [loadingPerformerServices, setLoadingPerformerServices] = useState({});

  const [bookingService, setBookingService] = useState(null);
  const [bookingPerformer, setBookingPerformer] = useState(null);

  useEffect(() => {
    const load = async () => {
      try {
        const bizRes = await api.get(`/business/${businessId}`);
        setBusiness(bizRes.data);
      } catch {
        setLoading(false);
        return;
      }
      const [perfRes, svcRes] = await Promise.allSettled([
        api.get(`/business/${businessId}/performers`),
        api.get(`/business/${businessId}/services`),
      ]);
      if (perfRes.status === 'fulfilled') setPerformers(perfRes.value.data);
      if (svcRes.status === 'fulfilled') setServices(svcRes.value.data);
      setLoading(false);
    };
    load();
  }, [businessId]);

  const togglePerformer = async (performer) => {
    const pid = performer.id;
    if (expandedPerformer === pid) {
      setExpandedPerformer(null);
      return;
    }
    setExpandedPerformer(pid);
    if (performerServices[pid]) return;

    setLoadingPerformerServices(prev => ({ ...prev, [pid]: true }));
    try {
      const res = await api.get(`/services/PerformerServices/${pid}`);
      setPerformerServices(prev => ({ ...prev, [pid]: res.data }));
    } catch {
      setPerformerServices(prev => ({ ...prev, [pid]: [] }));
    } finally {
      setLoadingPerformerServices(prev => ({ ...prev, [pid]: false }));
    }
  };

  const openBooking = (service, performer) => {
    setBookingService(service);
    setBookingPerformer(performer);
  };

  if (loading) {
    return (
      <div className={styles.page}>
        <Header onMenuToggle={() => setSidebarOpen(v => !v)} />
        <Sidebar open={sidebarOpen} onClose={() => setSidebarOpen(false)} />
        <main className={styles.main}>
          <div className={styles.container}>
            <div className={styles.skeletonHero} />
            <div className={styles.skeletonSection} />
          </div>
        </main>
      </div>
    );
  }

  if (!business) {
    return (
      <div className={styles.page}>
        <Header onMenuToggle={() => setSidebarOpen(v => !v)} />
        <Sidebar open={sidebarOpen} onClose={() => setSidebarOpen(false)} />
        <main className={styles.main}>
          <div className={styles.container}>
            <div className={styles.notFound}>Компания не найдена</div>
          </div>
        </main>
      </div>
    );
  }

  return (
    <div className={styles.page}>
      <Header onMenuToggle={() => setSidebarOpen(v => !v)} />
      <Sidebar open={sidebarOpen} onClose={() => setSidebarOpen(false)} />

      <main className={styles.main}>
        <div className={styles.container}>

          {/* breadcrumb */}
          <div className={styles.breadcrumb}>
            <Link to="/companies" className={styles.breadcrumbLink}>Компании</Link>
            <span className={styles.breadcrumbSep}> › </span>
            <span>{business.name}</span>
          </div>

          {/* ─── Company hero ─── */}
          <div className={styles.heroCard}>
            <div className={styles.heroIcon}>
              <Building2 size={36} strokeWidth={1.4} />
            </div>
            <div className={styles.heroInfo}>
              <h1 className={styles.heroName}>{business.name}</h1>
              {business.description && (
                <p className={styles.heroDesc}>{business.description}</p>
              )}
              {business.addressText && (
                <div className={styles.heroAddress}>
                  <MapPin size={14} strokeWidth={1.8} />
                  {business.addressText}
                </div>
              )}
            </div>
            <div className={styles.heroStats}>
              <div className={styles.statItem}>
                <span className={styles.statVal}>{performers.length}</span>
                <span className={styles.statLabel}>мастер{performers.length === 1 ? '' : performers.length >= 2 && performers.length <= 4 ? 'а' : 'ов'}</span>
              </div>
              <div className={styles.statItem}>
                <span className={styles.statVal}>{services.length}</span>
                <span className={styles.statLabel}>услуг{services.length === 1 ? 'а' : services.length >= 2 && services.length <= 4 ? 'и' : ''}</span>
              </div>
            </div>
          </div>

          {/* ─── Business services (all) ─── */}
          {services.length > 0 && (
            <div className={styles.section}>
              <h2 className={styles.sectionTitle}>Услуги компании</h2>
              <div className={styles.serviceGrid}>
                {services.map(s => {
                  // find performer for this service
                  const perf = performers.find(p => p.id === s.performerId) || null;
                  return (
                    <div
                      key={s.id}
                      className={styles.serviceCard}
                      onClick={() => openBooking(s, perf)}
                      role="button"
                      tabIndex={0}
                      onKeyDown={e => e.key === 'Enter' && openBooking(s, perf)}
                    >
                      <div className={styles.serviceCardTop}>
                        <div>
                          <h3 className={styles.serviceTitle}>{s.title}</h3>
                          {s.categoryName && (
                            <span className={styles.serviceCat}>{s.categoryName}</span>
                          )}
                        </div>
                        <span className={styles.servicePrice}>
                          {s.price.toLocaleString('ru-RU')} {s.currency}
                        </span>
                      </div>
                      {s.description && (
                        <p className={styles.serviceDesc}>{s.description}</p>
                      )}
                      <div className={styles.serviceMeta}>
                        <span className={styles.metaItem}>
                          <Clock size={12} strokeWidth={1.8} />
                          {s.durationMinutes} мин
                        </span>
                        {s.isRemote && (
                          <span className={styles.remoteBadge}>Выездной</span>
                        )}
                      </div>
                      {s.performerName && (
                        <div className={styles.servicePerformer}>
                          <User size={12} strokeWidth={1.8} />
                          {s.performerName}
                        </div>
                      )}
                      <div className={styles.bookHint}>Нажмите, чтобы записаться</div>
                    </div>
                  );
                })}
              </div>
            </div>
          )}

          {/* ─── Performers ─── */}
          {performers.length > 0 && (
            <div className={styles.section}>
              <h2 className={styles.sectionTitle}>Мастера</h2>
              <div className={styles.performerList}>
                {performers.map(p => (
                  <div key={p.id} className={styles.performerCard}>
                    <div
                      className={styles.performerHeader}
                      onClick={() => togglePerformer(p)}
                      role="button"
                      tabIndex={0}
                      onKeyDown={e => e.key === 'Enter' && togglePerformer(p)}
                    >
                      <div className={styles.performerLeft}>
                        <div className={styles.performerAvatar}>
                          {p.name?.charAt(0).toUpperCase() || '?'}
                        </div>
                        <div>
                          <div className={styles.performerName}>{p.name}</div>
                          <StarRating rating={p.rating} count={p.ratingCount || 0} />
                        </div>
                      </div>
                      <div className={styles.performerRight}>
                        <span className={styles.performerOrders}>{p.completedOrdersCount} заказов</span>
                        <Link
                          to={`/performer/${p.id}`}
                          className={styles.profileLink}
                          onClick={e => e.stopPropagation()}
                        >
                          Профиль
                        </Link>
                        {expandedPerformer === p.id
                          ? <ChevronUp size={18} strokeWidth={1.8} className={styles.chevron} />
                          : <ChevronDown size={18} strokeWidth={1.8} className={styles.chevron} />
                        }
                      </div>
                    </div>

                    {expandedPerformer === p.id && (
                      <div className={styles.performerServices}>
                        {loadingPerformerServices[p.id] ? (
                          <div className={styles.loadingText}>Загрузка услуг...</div>
                        ) : (performerServices[p.id] || []).length === 0 ? (
                          <div className={styles.noServices}>У мастера пока нет услуг</div>
                        ) : (
                          (performerServices[p.id] || []).map(s => (
                            <div
                              key={s.id}
                              className={styles.perfServiceCard}
                              onClick={() => openBooking(s, p)}
                              role="button"
                              tabIndex={0}
                              onKeyDown={e => e.key === 'Enter' && openBooking(s, p)}
                            >
                              <div className={styles.perfServiceRow}>
                                <div>
                                  <span className={styles.perfServiceTitle}>{s.title}</span>
                                  {s.isRemote && (
                                    <span className={styles.remoteBadge}>Выездной</span>
                                  )}
                                </div>
                                <div className={styles.perfServiceRight}>
                                  <span className={styles.perfServicePrice}>
                                    {s.price.toLocaleString('ru-RU')} {s.currency}
                                  </span>
                                  <span className={styles.perfServiceDur}>
                                    <Clock size={12} strokeWidth={1.8} />
                                    {s.durationMinutes} мин
                                  </span>
                                </div>
                              </div>
                              {s.description && (
                                <p className={styles.perfServiceDesc}>{s.description}</p>
                              )}
                              <div className={styles.bookHintSmall}>Записаться →</div>
                            </div>
                          ))
                        )}
                      </div>
                    )}
                  </div>
                ))}
              </div>
            </div>
          )}
        </div>
      </main>

      {bookingService && (
        <BookingModal
          service={bookingService}
          performer={bookingPerformer}
          business={business}
          onClose={() => { setBookingService(null); setBookingPerformer(null); }}
        />
      )}
    </div>
  );
};

export default CompanyPage;
