import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import Card from '../components/UI/Card';
import Input from '../components/UI/Input';
import Button from '../components/UI/Button';
import LinkText from '../components/UI/LinkText';
import styles from './LoginPage.module.css';

const LoginPage = () => {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [errors, setErrors] = useState({});
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();
    const { login } = useAuth();

    const validate = () => {
        const newErrors = {};
        if (!email.trim()) newErrors.email = 'Email обязателен';
        else if (!/\S+@\S+\.\S+/.test(email)) newErrors.email = 'Некорректный email';
        if (!password) newErrors.password = 'Пароль обязателен';
        else if (password.length < 8) newErrors.password = 'Минимум 8 символов';
        return newErrors;
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        const validationErrors = validate();
        if (Object.keys(validationErrors).length > 0) {
            setErrors(validationErrors);
            return;
        }
        setErrors({});
        setLoading(true);
        try {
            const userData = await login(email, password);
            navigate(userData?.role === 'Admin' ? '/admin' : '/');
        } catch (err) {
            if (err.response && err.response.data) {
                setErrors({ form: err.response.data.message || 'Неверные учетные данные' });
            } else {
                setErrors({ form: 'Ошибка сети, попробуйте позже' });
            }
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className={styles.container}>
            <Card>
                <h2 className={styles.title}>Вход</h2>
                {errors.form && <div className={styles.formError}>{errors.form}</div>}
                <form onSubmit={handleSubmit}>
                    <Input
                        label="Email"
                        id="email"
                        type="email"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        error={errors.email}
                        placeholder="Введите ваш email"
                        required
                    />
                    <Input
                        label="Пароль"
                        id="password"
                        type="password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        error={errors.password}
                        placeholder="Введите пароль"
                        required
                    />
                    <div className={styles.buttonContainer}>
                        <Button type="submit" disabled={loading}>
                            {loading ? 'Вход...' : 'Войти'}
                        </Button>
                    </div>
                </form>
                <div className={styles.links}>
                    <Link to="/forgot-password">
                        <LinkText>Забыли пароль?</LinkText>
                    </Link>
                    <Link to="/register">
                        <LinkText>Ещё нет аккаунта? Зарегистрироваться</LinkText>
                    </Link>
                </div>
            </Card>
        </div>
    );
};

export default LoginPage;