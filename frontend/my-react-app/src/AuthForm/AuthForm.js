import React, { useState, useEffect } from 'react'; // Імпортуємо React та хук useState, useEffect для роботи з станом і ефектами
import { useNavigate } from 'react-router-dom'; // Хук для навігації між сторінками
import './AuthForm.css';

const AuthForm = () => {
  const [login, setLogin] = useState(''); // Стан для збереження введеного логіну (початково порожній рядок)
  const [password, setPassword] = useState(''); // Стан для збереження введеного пароля (початково порожній рядок)
  const [message, setMessage] = useState(''); // Стан для збереження повідомлень (наприклад, для помилок чи підтверджень)
  const [userLoggedIn, setUserLoggedIn] = useState(false); // Стан для перевірки, чи користувач залогінений (початково false)
  const [showPassword, setShowPassword] = useState(false); // Стан для контролю видимості пароля (false — пароль прихований)
  const navigate = useNavigate(); // Хук для навігації між сторінками

  useEffect(() => { // Завантажуємо дані зі сховища при завантаженні компонента
    const savedLogin = localStorage.getItem('login');
    const savedPassword = localStorage.getItem('password');
    const savedUserLoggedIn = localStorage.getItem('userLoggedIn') === 'true';
    if (savedUserLoggedIn) {
      setLogin(savedLogin);
      setPassword(savedPassword);
      setUserLoggedIn(true);
    }
  }, []);

  const handleLogin = async () => {
    try {
      const response = await fetch(`https://localhost:7134/api/Users/${login}`);
      if (response.ok) {
        const user = await response.json();
        if (user.password === password) {
          setMessage(`Login successful: Welcome, ${user.login}`);
          setUserLoggedIn(true);
          // Збереження даних в localStorage
          localStorage.setItem('login', login);
          localStorage.setItem('password', password);
          localStorage.setItem('userLoggedIn', 'true');
        } else {
          setMessage('Login failed: Incorrect password.');
        }
      } else if (response.status === 404) {
        setMessage('Login failed: User not found.');
      } else {
        setMessage(`Login failed`);
      }
    } catch (error) {
      setMessage(`Error: ${error.message}`);
    }
  };

  const handleRegister = async () => {
    try {
      const response = await fetch('https://localhost:7134/api/Users', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ login, password }),
      });
      if (response.ok) {
        setMessage('Registration successful! You can now log in.');
      } else {
        setMessage(`Registration failed`);
      }
    } catch (error) {
      setMessage(`Error: ${error.message}`);
    }
  };

  const handleDelete = async () => {
    const confirmDelete = window.confirm(
      `Are you sure you want to delete user "${login}"?`
    );
    if (confirmDelete) {
      try {
        const response = await fetch(`https://localhost:7134/api/Users/${login}`, {
          method: 'DELETE',
        });
        if (response.ok) {
          setMessage(`User "${login}" has been successfully deleted.`);
          setUserLoggedIn(false);
          setLogin('');
          setPassword('');
          // Очищення даних в localStorage
          localStorage.removeItem('login');
          localStorage.removeItem('password');
          localStorage.removeItem('userLoggedIn');
        } else {
          const error = await response.json();
          setMessage(`Error deleting user: ${error.message}`);
        }
      } catch (error) {
        setMessage(`Error: ${error.message}`);
      }
    }
  };

  // Функція для перемикання показу/приховування пароля
  const togglePasswordVisibility = () => {
    setShowPassword(!showPassword);
  };

  // Функція для виходу з акаунту
  const handleLogout = () => {
    setUserLoggedIn(false);
    setLogin('');
    setPassword('');
    setMessage('You have successfully logged out.');
    // Очищення даних в localStorage
    localStorage.removeItem('login');
    localStorage.removeItem('password');
    localStorage.removeItem('userLoggedIn');
  };

  const handleOpen = () => {
    navigate('/tables'); // Перехід до нового компонента з таблицями
  };

  return (
    <div className="container">
      <h2>Authorization</h2>
      <div className="form">
        {!userLoggedIn ? (
          <>
            <label>
              Login:
              <input
                type="text"
                value={login}
                onChange={(e) => setLogin(e.target.value)}
                className="input"
              />
            </label>
            <label>
              Password:
              <div className="password-container">
                <input
                  type={showPassword ? 'text' : 'password'}
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  className="input"
                />
                <button
                  type="button"
                  onClick={togglePasswordVisibility}
                  className="show-password-btn"
                >
                  {showPassword ? 'Hide' : 'Show'}
                </button>
              </div>
            </label>
            <div className="buttons">
              <button onClick={handleLogin} className="button">
                Login
              </button>
              <button onClick={handleRegister} className="button">
                Register
              </button>
            </div>
          </>
        ) : (
          <>
            <h3>Welcome, {login}!</h3>
            <button onClick={handleLogout} className="logout-button">
              Log Out
            </button>
            <button onClick={handleDelete} className="delete-button">
              Delete User
            </button>
            {/* Додаємо кнопку Open, що веде на Google */}
            <button onClick={handleOpen} className="open-button">
              Open
            </button>
          </>
        )}
      </div>
      {message && <p className="message">{message}</p>}
    </div>
  );
};

export default AuthForm;