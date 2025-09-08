import React from 'react';
import { BrowserRouter as Router, Route, Routes } from 'react-router-dom';
import AuthForm from './AuthForm/AuthForm';
import TablesPage from './TablesPage/TablesPage';
import { Navigate } from 'react-router-dom';

const ProtectedRoute = ({ children }) => {
  const isLoggedIn = localStorage.getItem('userLoggedIn') === 'true';
  if (!isLoggedIn) {
    return <Navigate to="/" replace />; // Якщо користувач не залогінений, перенаправляємо на сторінку авторизації
  }
  return children; // Якщо користувач залогінений, рендеримо вміст
};

const App = () => {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<AuthForm />} />
        {/* Окружаємо таблиці в ProtectedRoute, щоб обмежити доступ */}
        <Route path="/tables" element={<ProtectedRoute><TablesPage /></ProtectedRoute>} />
      </Routes>
    </Router>
  );
};

export default App;