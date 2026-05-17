import { useState } from 'react';
import api from '../../services/api';
import Button from '../UI/Button';
import Input from '../UI/Input';
import styles from './EmployeeInvite.module.css';

const EmployeeInvite = ({ businessId }) => {
  const [email, setEmail] = useState('');
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState('');

  const handleInvite = async () => {
    setMessage('');
    if (!email.trim()) return;
    setLoading(true);
    try {
      await api.post(`/business/${businessId}/invite`, { email });
      setEmail('');
      setMessage('Приглашение отправлено');
    } catch (err) {
      setMessage(err.response?.data?.message || 'Ошибка отправки');
    } finally { setLoading(false); }
  };

  return (
    <div className={styles.card}>
      <h2 className={styles.cardTitle}>Пригласить сотрудника</h2>
      <div className={styles.form}>
        <Input type="email" placeholder="Email сотрудника" value={email} onChange={e => setEmail(e.target.value)} />
        <Button onClick={handleInvite} disabled={loading}>
          {loading ? 'Отправка...' : 'Отправить приглашение'}
        </Button>
      </div>
    {message && <p className={message.includes('Ошибка') ? styles.error : styles.success}>{message}</p>}    </div>
  );
};

export default EmployeeInvite;