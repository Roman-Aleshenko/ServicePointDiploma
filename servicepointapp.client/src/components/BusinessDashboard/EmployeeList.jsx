import { useState, useEffect } from 'react';
import api from '../../services/api';
import Button from '../UI/Button';
import styles from './EmployeeList.module.css';

const getInitials = (name, id) => {
  if (!name) return `#${id}`;
  const parts = name.trim().split(' ');
  return parts.length >= 2
    ? (parts[0][0] + parts[1][0]).toUpperCase()
    : parts[0].slice(0, 2).toUpperCase();
};

const EmployeeList = ({ businessId }) => {
  const [employees, setEmployees] = useState([]);
  const [errorMsg, setErrorMsg] = useState('');

  const fetchEmployees = async () => {
    try {
      const { data } = await api.get(`/business/${businessId}/performers`);
      setEmployees(data);
      setErrorMsg('');
    } catch {
      setErrorMsg('Не удалось загрузить сотрудников');
    }
  };

  useEffect(() => { fetchEmployees(); }, [businessId]);

  const removePerformer = async (performerId) => {
    if (!window.confirm('Удалить сотрудника?')) return;
    try {
      await api.delete(`/business/${businessId}/performers/${performerId}`);
      fetchEmployees();
    } catch { setErrorMsg('Ошибка удаления'); }
  };

  return (
    <div className={styles.card}>
      <h2 className={styles.cardTitle}>Сотрудники</h2>
      {errorMsg && <div className={styles.error}>{errorMsg}</div>}
      <ul className={styles.list}>
        {employees.map(emp => (
          <li key={emp.id} className={styles.item}>
            <div className={styles.itemLeft}>
              <div className={styles.avatar}>{getInitials(emp.name, emp.id)}</div>
              <div>
                <div className={styles.empName}>{emp.name || `Сотрудник ${emp.id}`}</div>
                <div className={styles.empMeta}>
                  {emp.rating > 0 && <span className={styles.rating}>★ {emp.rating.toFixed(1)}</span>}
                  <span className={styles.empId}>{emp.completedOrdersCount} заказов</span>
                </div>
              </div>
            </div>
            <Button variant="secondary" onClick={() => removePerformer(emp.id)}>✕</Button>
          </li>
        ))}
        {employees.length === 0 && <li className={styles.empty}>Нет сотрудников</li>}
      </ul>
    </div>
  );
};

export default EmployeeList;
