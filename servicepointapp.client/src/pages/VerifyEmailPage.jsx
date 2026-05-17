import { useState } from 'react';
import { useSearchParams, useNavigate } from 'react-router-dom';
import api from '../services/api';
import Card from '../components/UI/Card';
import Input from '../components/UI/Input';
import Button from '../components/UI/Button';
import LinkText from '../components/UI/LinkText';
import styles from './VerifyEmailPage.module.css';
import { useAuth } from '../context/AuthContext';

const VerifyEmailPage = () => {
  const [searchParams] = useSearchParams();
  const email = searchParams.get('email') || '';
  const [code, setCode] = useState('');
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();
  const { updateUser } = useAuth();

  const handleVerify = async (e) => {
    e.preventDefault();
    if (!code.trim()) {
      setError('Введите код');
      return;
    }
    setError('');
    setMessage('');
    setLoading(true);
    try {
      const res = await api.post('/UserAccount/VerifyEmail', { email, code });
      localStorage.setItem('accessToken', res.data.accessToken);
      localStorage.setItem('refreshToken', res.data.refreshToken);
      const userData = await updateUser();
      if (userData && userData.name) {
        navigate('/');
      } else {
        navigate('/profile');
      }
    } catch (err) {
      setError(err.response?.data?.message || 'Неверный код или истёк');
    } finally {
      setLoading(false);
    }
  };

  const handleResend = async () => {
    setMessage('');
    setError('');
    setLoading(true);
    try {
      await api.post('/UserAccount/ResendVerificationCode', { email });
      setMessage('Новый код отправлен');
    } catch (err) {
      setError(err.response?.data?.message || 'Ошибка отправки');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className={styles.container}>
      <Card>
        <h2 className={styles.title}>Подтверждение email</h2>
        <p className={styles.info}>
          Мы отправили код на <strong>{email}</strong>. Введите его ниже.
        </p>
        {message && <div className={styles.successMessage}>{message}</div>}
        {error && <div className={styles.formError}>{error}</div>}
        <form onSubmit={handleVerify}>
          <Input
            label="Код подтверждения"
            id="code"
            type="text"
            value={code}
            onChange={(e) => setCode(e.target.value)}
            placeholder="6-значный код"
            required
          />
          <div className={styles.buttonContainer}>
            <Button type="submit" disabled={loading}>
              {loading ? 'Проверка...' : 'Подтвердить'}
            </Button>
          </div>
        </form>
        <div className={styles.resendBlock}>
          <span>Не пришёл код? </span>
          <LinkText onClick={handleResend}>Отправить повторно</LinkText>
        </div>
      </Card>
    </div>
  );
};

export default VerifyEmailPage;