import { useState, useEffect } from 'react';
import api from '../../services/api';
import BusinessInfo from './BusinessInfo';
import EmployeeList from './EmployeeList';
import EmployeeInvite from './EmployeeInvite';
import ServicesList from './ServicesList';
import ScheduleManager from './ScheduleManager';
import BusinessCalendar from './BusinessCalendar';
import Button from '../UI/Button';
import styles from './BusinessDashboard.module.css';

const BusinessDashboard = ({ onCreateBusiness }) => {
  const [business, setBusiness] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const loadBusiness = async () => {
    try {
      const { data } = await api.get('/business/my');
      setBusiness(data);
      setError('');
    } catch {
      setError('Не удалось загрузить данные компании');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { loadBusiness(); }, []);

  if (loading) return <div className={styles.status}>Загрузка...</div>;
  if (error) return <div className={styles.status}>{error}</div>;

  if (!business) {
    return (
      <div className={styles.emptyBlock}>
        <div className={styles.card}>
          <h2 className={styles.cardTitle}>У вас пока нет компании</h2>
          <p className={styles.description}>
            Создав компанию, вы сможете указывать стационарный адрес, добавлять
            сотрудников и управлять их графиком.
          </p>
          <Button onClick={onCreateBusiness}>Создать компанию</Button>
        </div>
      </div>
    );
  }

  return (
    <div className={styles.dashboard}>
      <h1 className={styles.title}>Управление компанией</h1>
      <div className={styles.grid}>
        <BusinessInfo business={business} onUpdate={loadBusiness} />
        <EmployeeList businessId={business.id} />
        <ServicesList businessId={business.id} />
        <EmployeeInvite businessId={business.id} />
        <ScheduleManager businessId={business.id} />
      </div>
      <div className={styles.calendarSection}>
        <BusinessCalendar />
      </div>
    </div>
  );
};

export default BusinessDashboard;
