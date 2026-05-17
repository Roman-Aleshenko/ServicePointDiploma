import { useState } from 'react';
import api from '../../services/api';
import Input from '../UI/Input';
import Button from '../UI/Button';
import styles from './SettingsModal.module.css';

const SettingsModal = ({ onClose }) => {
  // Поля для смены пароля
  const [oldPassword, setOldPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [changeMsg, setChangeMsg] = useState('');
  const [changeLoading, setChangeLoading] = useState(false);

  // Поля для восстановления пароля
  const [resetEmail, setResetEmail] = useState('');
  const [resetCode, setResetCode] = useState('');
  const [resetNewPassword, setResetNewPassword] = useState('');
  const [resetMsg, setResetMsg] = useState('');
  const [resetLoading, setResetLoading] = useState(false);
  const [resetStep, setResetStep] = useState(1); // 1 - ввод email, 2 - ввод кода и нового пароля

  const handleChangePassword = async (e) => {
    e.preventDefault();
    setChangeLoading(true);
    setChangeMsg('');
    try {
      await api.post('/Profile/UpdatePassword', { oldPassword, newPassword });
      setChangeMsg('Пароль успешно изменён');
      setOldPassword('');
      setNewPassword('');
    } catch (err) {
      setChangeMsg(err.response?.data?.message || 'Ошибка смены пароля');
    } finally {
      setChangeLoading(false);
    }
  };

  const handleSendResetCode = async (e) => {
    e.preventDefault();
    if (!resetEmail.trim()) return;
    setResetLoading(true);
    setResetMsg('');
    try {
      await api.post('/UserAccount/ForgotPassword', { email: resetEmail });
      setResetMsg('Код отправлен на почту');
      setResetStep(2);
    } catch (err) {
      setResetMsg(err.response?.data?.message || 'Ошибка отправки');
    } finally {
      setResetLoading(false);
    }
  };

  const handleResetPassword = async (e) => {
    e.preventDefault();
    if (!resetCode || !resetNewPassword) return;
    setResetLoading(true);
    setResetMsg('');
    try {
      await api.post('/UserAccount/ResetPassword', {
        email: resetEmail,
        code: resetCode,
        newPassword: resetNewPassword,
        confirmPassword: resetNewPassword,
      });
      setResetMsg('Пароль успешно изменён! Можете закрыть окно.');
      setResetStep(1);
      setResetEmail('');
      setResetCode('');
      setResetNewPassword('');
    } catch (err) {
      setResetMsg(err.response?.data?.message || 'Ошибка сброса пароля');
    } finally {
      setResetLoading(false);
    }
  };

  return (
    <div className={styles.overlay} onClick={onClose}>
      <div className={styles.modal} onClick={(e) => e.stopPropagation()}>
        <button className={styles.closeBtn} onClick={onClose}>✕</button>
        <h2 className={styles.title}>Настройки безопасности</h2>

        <div className={styles.content}>
          <div className={styles.actionBlock}>
            <h3>Сменить пароль</h3>
            {changeMsg && <div className={styles.message}>{changeMsg}</div>}
            <form onSubmit={handleChangePassword}>
              <Input label="Старый пароль" type="password" value={oldPassword} onChange={e => setOldPassword(e.target.value)} required />
              <Input label="Новый пароль" type="password" value={newPassword} onChange={e => setNewPassword(e.target.value)} required minLength={8} />
              <div className={styles.btnRow}>
                <Button type="submit" disabled={changeLoading}>{changeLoading ? 'Смена...' : 'Сменить пароль'}</Button>
              </div>
            </form>
          </div>

          <div className={styles.divider} />

          <div className={styles.actionBlock}>
            <h3>Восстановить пароль</h3>
            {resetMsg && <div className={styles.message}>{resetMsg}</div>}
            {resetStep === 1 ? (
              <form onSubmit={handleSendResetCode}>
                <Input label="Email" type="email" value={resetEmail} onChange={e => setResetEmail(e.target.value)} required />
                <div className={styles.btnRow}>
                  <Button type="submit" disabled={resetLoading}>{resetLoading ? 'Отправка...' : 'Отправить код'}</Button>
                </div>
              </form>
            ) : (
              <form onSubmit={handleResetPassword}>
                <Input label="Код подтверждения" value={resetCode} onChange={e => setResetCode(e.target.value)} required />
                <Input label="Новый пароль" type="password" value={resetNewPassword} onChange={e => setResetNewPassword(e.target.value)} required minLength={8} />
                <div className={styles.btnRow}>
                  <Button type="submit" disabled={resetLoading}>{resetLoading ? 'Сброс...' : 'Сбросить пароль'}</Button>
                </div>
              </form>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};

export default SettingsModal;