import { useState } from 'react';
import { Link } from 'react-router-dom';
import api from '../services/api';
import Card from '../components/UI/Card';
import Input from '../components/UI/Input';
import Button from '../components/UI/Button';
import LinkText from '../components/UI/LinkText';
import styles from './ForgotPasswordPage.module.css';

const ForgotPasswordPage = () => {
    const [email, setEmail] = useState('');
    const [message, setMessage] = useState('');
    const [error, setError] = useState('');
    const [loading, setLoading] = useState(false);

    const handleSubmit = async (e) => {
        e.preventDefault();
        if (!email.trim()) {
            setError('Email обязателен');
            return;
        }
        if (!/\S+@\S+\.\S+/.test(email)) {
            setError('Некорректный email');
            return;
        }
        setError('');
        setMessage('');
        setLoading(true);
        try {
            await api.post('/UserAccount/ForgotPassword', { email });
            setMessage('Код отправлен на почту. Проверьте ваш ящик.');
        } catch (err) {
            setError(err.response?.data?.message || 'Ошибка отправки кода');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className={styles.container}>
            <Card>
                <h2 className={styles.title}>Восстановление пароля</h2>
                {error && <div className={styles.formError}>{error}</div>}
                {message && <div className={styles.successMessage}>{message}</div>}
                <form onSubmit={handleSubmit}>
                    <Input
                        label="Email"
                        id="email"
                        type="email"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        placeholder="Введите ваш email"
                        required
                    />
                    <div className={styles.buttonContainer}>
                        <Button type="submit" disabled={loading}>
                            {loading ? 'Отправка...' : 'Отправить код'}
                        </Button>
                    </div>
                </form>
                <div className={styles.links}>
                    <Link to="/login">
                        <LinkText>Вспомнили пароль? Войти</LinkText>
                    </Link>
                </div>
            </Card>
        </div>
    );
};

export default ForgotPasswordPage;