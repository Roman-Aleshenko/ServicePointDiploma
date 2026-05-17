import { useState, useEffect } from 'react';
import api from '../../services/api';
import Button from '../UI/Button';
import AddServiceModal from './AddServiceModal';
import styles from './ServicesList.module.css';

const ServicesList = ({ businessId }) => {
  const [services, setServices] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [errorMsg, setErrorMsg] = useState('');

  const deleteService = async (serviceId) => {
    if (!window.confirm('Удалить услугу?')) return;
    try {
      await api.delete(`/business/services/${serviceId}`);
      fetchServices();
    } catch { setErrorMsg('Ошибка удаления'); }
  };

  const fetchServices = async () => {
    try {
      const { data } = await api.get(`/business/${businessId}/services`);
      setServices(data);
      setErrorMsg('');
    } catch {
      setErrorMsg('Не удалось загрузить услуги');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { fetchServices(); }, [businessId]);

  return (
    <div className={styles.card}>
      <h2 className={styles.cardTitle}>Услуги</h2>
      {errorMsg && <div className={styles.error}>{errorMsg}</div>}

      {loading ? (
        <div className={styles.loading}>Загрузка...</div>
      ) : services.length === 0 ? (
        <div className={styles.empty}>Нет услуг</div>
      ) : (
        <ul className={styles.list}>
          {services.map(s => (
            <li key={s.id} className={styles.item}>
              <div className={styles.itemLeft}>
                <div className={styles.itemIcon}>✦</div>
                <span className={styles.itemName}>{s.title}</span>
              </div>
              <div className={styles.itemBadges}>
                <span className={styles.badge}>{s.price} {s.currency}</span>
                <span className={styles.badgeDuration}>{s.durationMinutes} мин</span>
                <Button variant="secondary" onClick={() => deleteService(s.id)}>✕</Button>
              </div>
            </li>
          ))}
        </ul>
      )}

      <div className={styles.buttonWrapper}>
        <Button onClick={() => setShowModal(true)}>Добавить услугу</Button>
      </div>

      {showModal && (
        <AddServiceModal
          businessId={businessId}
          onClose={() => setShowModal(false)}
          onSuccess={fetchServices}
        />
      )}
    </div>
  );
};

export default ServicesList;
