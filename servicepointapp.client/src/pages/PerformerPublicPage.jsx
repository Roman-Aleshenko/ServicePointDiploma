import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { Star, MapPin, Clock, ExternalLink, MessageCircle, Briefcase } from 'lucide-react';
import api from '../services/api';
import Header from '../components/Header/Header';
import Sidebar from '../components/Sidebar/Sidebar';
import BookingModal from '../components/BookingModal/BookingModal';
import styles from './PerformerPublicPage.module.css';

const StarRating = ({ rating, count }) => (
  <div className={styles.stars}>
    {[1, 2, 3, 4, 5].map(s => (
      <Star
        key={s}
        size={15}
        strokeWidth={1.5}
        className={s <= Math.round(rating) ? styles.starFilled : styles.starEmpty}
        fill={s <= Math.round(rating) ? 'currentColor' : 'none'}
      />
    ))}
    <span className={styles.ratingVal}>
      {rating > 0 ? rating.toFixed(1) : 'Новый'}
    </span>
    {count > 0 && <span className={styles.ratingCount}>· {count} отзыв{count === 1 ? '' : count < 5 ? 'а' : 'ов'}</span>}
  </div>
);

const PerformerPublicPage = () => {
  const { performerId } = useParams();
  const navigate = useNavigate();
  const [performer, setPerformer] = useState(null);
  const [services, setServices] = useState([]);
  const [loading, setLoading] = useState(true);
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [bookingService, setBookingService] = useState(null);

  useEffect(() => {
    const load = async () => {
      try {
        const [perfRes, servRes] = await Promise.all([
          api.get(`/Profile/performer/${performerId}`),
          api.get(`/services/PerformerServices/${performerId}`)
        ]);
        setPerformer(perfRes.data);
        setServices(servRes.data);
      } catch {
        /* ignore */
      } finally {
        setLoading(false);
      }
    };
    load();
  }, [performerId]);

  const handleChat = () => {
    if (performer?.userId) {
      navigate(`/chat?userId=${performer.userId}&userName=${encodeURIComponent(performer.name)}`);
    }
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

  if (!performer) {
    return (
      <div className={styles.page}>
        <Header onMenuToggle={() => setSidebarOpen(v => !v)} />
        <Sidebar open={sidebarOpen} onClose={() => setSidebarOpen(false)} />
        <main className={styles.main}>
          <div className={styles.container}>
            <div className={styles.notFound}>Мастер не найден</div>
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

          {/* ─── Hero card ─── */}
          <div className={styles.heroCard}>
            <div className={styles.heroLeft}>
              <div className={styles.avatar}>
                {performer.name ? performer.name.charAt(0).toUpperCase() : '?'}
              </div>
              <div className={styles.heroInfo}>
                <h1 className={styles.heroName}>{performer.name}</h1>
                <StarRating rating={performer.rating} count={performer.ratingCount} />
                <div className={styles.heroBadges}>
                  {performer.city && (
                    <span className={styles.badge}>
                      <MapPin size={12} strokeWidth={1.8} />
                      {performer.city}
                    </span>
                  )}
                  <span className={`${styles.badge} ${performer.isRemoteWorker ? styles.badgeRemote : ''}`}>
                    {performer.isRemoteWorker ? 'Выездной' : 'Стационарный'}
                  </span>
                </div>
              </div>
            </div>

            <div className={styles.heroStats}>
              <div className={styles.statItem}>
                <span className={styles.statVal}>{performer.completedOrdersCount}</span>
                <span className={styles.statLabel}>заказов</span>
              </div>
              {performer.rating > 0 && (
                <div className={styles.statItem}>
                  <span className={styles.statVal}>{performer.rating.toFixed(1)}</span>
                  <span className={styles.statLabel}>рейтинг</span>
                </div>
              )}
              <div className={styles.statItem}>
                <span className={styles.statVal}>{services.length}</span>
                <span className={styles.statLabel}>услуг</span>
              </div>
            </div>
          </div>

          <div className={styles.contentGrid}>
            <div className={styles.leftCol}>

              {/* About */}
              {performer.description && (
                <div className={styles.section}>
                  <h2 className={styles.sectionTitle}>О мастере</h2>
                  <p className={styles.aboutText}>{performer.description}</p>
                </div>
              )}

              {/* Business address */}
              {performer.businessAddressText && (
                <div className={styles.section}>
                  <h2 className={styles.sectionTitle}>Адрес</h2>
                  <div className={styles.addressRow}>
                    <MapPin size={15} strokeWidth={1.8} className={styles.addressIcon} />
                    <span className={styles.addressText}>{performer.businessAddressText}</span>
                  </div>
                </div>
              )}

              {/* Portfolio */}
              {performer.portfolioUrl && (
                <div className={styles.section}>
                  <h2 className={styles.sectionTitle}>Портфолио</h2>
                  <a
                    href={performer.portfolioUrl}
                    target="_blank"
                    rel="noreferrer"
                    className={styles.portfolioLink}
                  >
                    <ExternalLink size={14} strokeWidth={1.8} />
                    Открыть портфолио
                  </a>
                </div>
              )}

              {/* Certificates */}
              {performer.certificates && (
                <div className={styles.section}>
                  <h2 className={styles.sectionTitle}>Сертификаты</h2>
                  <p className={styles.aboutText}>{performer.certificates}</p>
                </div>
              )}

              {/* Chat button */}
              <button className={styles.chatBtn} onClick={handleChat}>
                <MessageCircle size={18} strokeWidth={1.8} />
                Написать сообщение
              </button>

            </div>

            {/* ─── Services ─── */}
            <div className={styles.rightCol}>
              <h2 className={styles.sectionTitle}>Услуги</h2>
              {services.length === 0 ? (
                <div className={styles.noServices}>
                  <Briefcase size={32} strokeWidth={1.2} className={styles.noServicesIcon} />
                  <p>Мастер пока не добавил услуги</p>
                </div>
              ) : (
                <div className={styles.serviceList}>
                  {services.map(s => (
                    <div
                      key={s.id}
                      className={styles.serviceCard}
                      onClick={() => setBookingService(s)}
                      style={{ cursor: 'pointer' }}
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
                      <div className={styles.bookHint}>Нажмите, чтобы записаться →</div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>

        </div>
      </main>

      {bookingService && (
        <BookingModal
          service={bookingService}
          performer={performer}
          business={null}
          onClose={() => setBookingService(null)}
        />
      )}
    </div>
  );
};

export default PerformerPublicPage;
