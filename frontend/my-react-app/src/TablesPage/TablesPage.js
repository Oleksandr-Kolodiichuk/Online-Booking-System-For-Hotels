import React, { useState, useEffect } from 'react';
import './TablesPage.css';

const TablesPage = () => {
  const [activeTab, setActiveTab] = useState(1); // Стан для вибраної вкладки
  const [rooms, setRooms] = useState([]); // Стан для зберігання списку кімнат
  const [loading, setLoading] = useState(true); // Стан для відображення індикатора завантаження
  const [currentRoom, setCurrentRoom] = useState(null); // Стан для зберігання поточної вибраної кімнати
  const [editedRoom, setEditedRoom] = useState(null); // Стан для зберігання редагованої кімнати, тобто кімнати, яку користувач редагує
  const [newRoom, setNewRoom] = useState({ roomNumber: '', roomType: 'Single' }); // Стан для зберігання нової кімнати, яку користувач додає, з полями для номера кімнати і типу кімнати
  const [guests, setGuests] = useState([]); // Стан для зберігання списку гостей
  const [currentGuest, setCurrentGuest] = useState(null); // Стан для зберігання поточного вибраного гостя
  const [editedGuest, setEditedGuest] = useState(null); // Стан для зберігання редагованого гостя
  const [userLogin, setUserLogin] = useState(''); // Стан для зберігання логіну користувача
  const [newGuest, setNewGuest] = useState({
    passNumber: '',
    firstname: '',
    lastname: '',
    phoneNumber: '',
    roomNumber: '',
  }); // Стан для зберігання нового гостя, якого користувач додає, з відповідними полями
  useEffect(() => {
    const login = localStorage.getItem('login');
    if (login) {
      setUserLogin(login);
    }
  }, []);

  // Виклик API для отримання всіх кімнат
  const fetchRooms = async () => {
    try {
      const response = await fetch('https://localhost:7134/api/Rooms');
      if (response.ok) {
        const data = await response.json();
        setRooms(data);
      } else {
        console.error('Failed to fetch rooms');
        alert('Не вдалося завантажити кімнати');
      }
    } catch (error) {
      console.error('Error fetching rooms:', error);
      alert('Помилка при завантаженні кімнат');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    // Виклик API для отримання кімнат і гостей
    const fetchData = async () => {
        await Promise.all([fetchRooms(), fetchGuests()]); // Дозволяє паралельно виконати обидва запити, чекаючи, поки обидва вони завершаться
    };
    fetchData();
    const interval = setInterval(fetchData, 5000); // Оновлення кожні 5 секунд
    return () => clearInterval(interval); // Очищення інтервалу при розмонтуванні компонента
}, []);

  const handleAddRoom = async () => {
    try {
      const response = await fetch('https://localhost:7134/api/Rooms', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(newRoom),
      });
      if (response.ok) {
        alert('Кімната успішно додана');
        console.log('Room added successfully');
        fetchRooms();
        setNewRoom({ roomNumber: '', roomType: 'Single' });
      } else {
        console.error('Failed to add room');
        alert('Не вдалося додати кімнату');
      }
    } catch (error) {
      console.error('Error adding room:', error);
      alert('Помилка при додаванні кімнати');
    }
  };

  const handleEditRoom = (room) => {
    if (currentRoom && currentRoom.roomNumber === room.roomNumber) {
      setCurrentRoom(null);
      setEditedRoom(null);
    } else {
      localStorage.setItem('oldRoomNumber', room.roomNumber);
      setCurrentRoom(room);
      setEditedRoom({ ...room });
    }
  };

  const handleUpdateRoom = async (updatedRoom) => {
    const oldRoomNumber = localStorage.getItem('oldRoomNumber');
    try {
      const response = await fetch(`https://localhost:7134/api/Rooms/${oldRoomNumber}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(updatedRoom),
      });
      if (response.ok) {
        alert('Кімната успішно оновлена');
        console.log('Room updated successfully');
        fetchRooms();
        setCurrentRoom(null);
        setEditedRoom(null);
        localStorage.removeItem('oldRoomNumber');
      } else {
        console.error('Failed to update room');
        alert('Не вдалося оновити кімнату');
      }
    } catch (error) {
      console.error('Error updating room:', error);
      alert('Помилка при оновленні кімнати');
    }
  };

  const handleDeleteRoom = async (roomNumber) => {
    try {
      const response = await fetch(`https://localhost:7134/api/Rooms/${roomNumber}`, {
        method: 'DELETE',
      });
      if (response.ok) {
        alert('Кімната успішно видалена');
        console.log('Room deleted successfully');
        fetchRooms();
      } else {
        console.error('Failed to delete room');
        alert('Не вдалося видалити кімнату');
      }
    } catch (error) {
      console.error('Error deleting room:', error);
      alert('Помилка при видаленні кімнати');
    }
  };

  const fetchGuests = async () => {
    try {
      const response = await fetch('https://localhost:7134/api/Guests');
      if (response.ok) {
        const data = await response.json();
        setGuests(data);
      } else {
        console.error('Failed to fetch guests');
        alert('Не вдалося завантажити гостей');
      }
    } catch (error) {
      console.error('Error fetching guests:', error);
      alert('Помилка при завантаженні гостей');
    } finally {
      setLoading(false);
    }
  };

  const handleAddGuest = async () => {
    try {
      const response = await fetch('https://localhost:7134/api/Guests', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(newGuest),
      });
      if (response.ok) {
        alert('Гість успішно доданий');
        console.log('Guest added successfully');
        fetchGuests();
        setNewGuest({
          passNumber: '',
          firstname: '',
          lastname: '',
          phoneNumber: '',
          roomNumber: '',
        }); // Очищення полів
      } else {
        console.error('Failed to add guest');
        alert('Не вдалося додати гостя');
      }
    } catch (error) {
      console.error('Error adding guest:', error);
      alert('Помилка при додаванні гостя');
    }
  };

  const handleEditGuest = (guest) => {
    if (currentGuest && currentGuest.passNumber === guest.passNumber) {
      setCurrentGuest(null);
      setEditedGuest(null);
    } else {
      localStorage.setItem('oldPassNumber', guest.passNumber);
      setCurrentGuest(guest);
      setEditedGuest({ ...guest });
    }
  };

  const handleUpdateGuest = async (updatedGuest) => {
    const oldPassNumber = localStorage.getItem('oldPassNumber');
    try {
      const response = await fetch(`https://localhost:7134/api/Guests/${oldPassNumber}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(updatedGuest),
      });
      if (response.ok) {
        alert('Гість успішно оновлений');
        console.log('Guest updated successfully');
        fetchGuests();
        setCurrentGuest(null);
        setEditedGuest(null);
        localStorage.removeItem('oldPassNumber');
      } else {
        console.error('Failed to update guest');
        alert('Не вдалося оновити гостя');
      }
    } catch (error) {
      console.error('Error updating guest:', error);
      alert('Помилка при оновленні гостя');
    }
  };

  const handleDeleteGuest = async (passNumber) => {
    try {
      const response = await fetch(`https://localhost:7134/api/Guests/${passNumber}`, {
        method: 'DELETE',
      });
      if (response.ok) {
        alert('Гість успішно видалений');
        console.log('Guest deleted successfully');
        fetchGuests();
      } else {
        console.error('Failed to delete guest');
        alert('Не вдалося видалити гостя');
      }
    } catch (error) {
      console.error('Error deleting guest:', error);
      alert('Помилка при видаленні гостя');
    }
  };

  const handleTabClick = (tabIndex) => {
    setActiveTab(tabIndex);
  };

  return (
    <div className="tables-container">
           <div className="header">
      <div className="user-login">
        {userLogin ? `${userLogin}` : 'Guest'}
      </div>
    </div>
      <div className="tabs">
        <button
          className={`tab-button ${activeTab === 1 ? 'active' : ''}`}
          onClick={() => handleTabClick(1)}>Rooms</button>
        <button
          className={`tab-button ${activeTab === 2 ? 'active' : ''}`}
          onClick={() => handleTabClick(2)}>Guests</button>
      </div>
      <div className="table-content">
        {activeTab === 1 && (
          <div>
            {loading ? (
              <p>Loading rooms...</p>
            ) : (
              <table className="table">
                <thead>
                  <tr>
                    <th>Room Number</th>
                    <th>Room Type</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {rooms.map((room) => (
                    <tr key={room.roomNumber}>
                      <td>{room.roomNumber}</td>
                      <td>{room.roomType}</td>
                      <td>
                        <button className="edit" onClick={() => handleEditRoom(room)}>
                          {currentRoom && currentRoom.roomNumber === room.roomNumber
                            ? 'Cancel Edit'
                            : 'Edit'}
                        </button>
                        <button className="delete" onClick={() => handleDeleteRoom(room.roomNumber)}>
                          Delete
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}

            <div className="add-edit-room">
              <h3>Add New Room</h3>
              <form
                onSubmit={(e) => {
                  e.preventDefault();
                  handleAddRoom();
                }}>
                <input
                  type="text"
                  name="roomNumber"
                  placeholder="Room Number"
                  value={newRoom.roomNumber}
                  onChange={(e) => setNewRoom({ ...newRoom, roomNumber: e.target.value })}
                  required
                />
                <div>
                  <label>
                    Room Type:
                    <select
                      name="roomType"
                      value={newRoom.roomType}
                      onChange={(e) => setNewRoom({ ...newRoom, roomType: e.target.value })}
                      required
                    >
                      <option value="Single">Single</option>
                      <option value="Double">Double</option>
                      <option value="Suite">Suite</option>
                    </select>
                  </label>
                </div>
                <button class="submit_button" type="submit">Add Room</button>
              </form>
            </div>
          </div>
        )}

{activeTab === 2 && (
          <div>
            {loading ? (
              <p>Loading guests...</p>
            ) : (
              <table className="table">
                <thead>
                  <tr>
                    <th>Pass Number</th>
                    <th>First Name</th>
                    <th>Last Name</th>
                    <th>Phone Number</th>
                    <th>Room Number</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {guests.map((guest) => (
                    <tr key={guest.passNumber}>
                      <td>{guest.passNumber}</td>
                      <td>{guest.firstname}</td>
                      <td>{guest.lastname}</td>
                      <td>{guest.phoneNumber}</td>
                      <td>{guest.roomNumber}</td>
                      <td>
                        <button className="edit" onClick={() => handleEditGuest(guest)}>
                          {currentGuest && currentGuest.passNumber === guest.passNumber
                            ? 'Cancel Edit'
                            : 'Edit'}
                        </button>
                        <button className="delete" onClick={() => handleDeleteGuest(guest.passNumber)}>
                          Delete
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}

            <div className="add-edit-guest">
              <h3>Add New Guest</h3>
              <form
                onSubmit={(e) => {
                  e.preventDefault();
                  handleAddGuest();
                }}
              >
                <input
                  type="text"
                  name="passNumber"
                  placeholder="Pass Number"
                  value={newGuest.passNumber}
                  onChange={(e) => setNewGuest({ ...newGuest, passNumber: e.target.value })}
                  required
                />
                <input
                  type="text"
                  name="firstname"
                  placeholder="First Name"
                  value={newGuest.firstname}
                  onChange={(e) => setNewGuest({ ...newGuest, firstname: e.target.value })}
                  required
                />
                <input
                  type="text"
                  name="lastname"
                  placeholder="Last Name"
                  value={newGuest.lastname}
                  onChange={(e) => setNewGuest({ ...newGuest, lastname: e.target.value })}
                  required
                />
                <input
                  type="text"
                  name="phoneNumber"
                  placeholder="Phone Number"
                  value={newGuest.phoneNumber}
                  onChange={(e) => setNewGuest({ ...newGuest, phoneNumber: e.target.value })}
                  required
                />
                <input
                  type="text"
                  name="roomNumber"
                  placeholder="Room Number"
                  value={newGuest.roomNumber}
                  onChange={(e) => setNewGuest({ ...newGuest, roomNumber: e.target.value })}
                  required
                />
                <button type="submit">Add Guest</button>
              </form>
            </div>
          </div>
        )}
      </div>

      {currentRoom && (
        <div className="add-edit-room">
          <h3>Edit Room</h3>
          <form
            onSubmit={(e) => {
              e.preventDefault();
              const updatedRoom = {
                roomNumber: editedRoom.roomNumber,
                roomType: editedRoom.roomType,
              };
              handleUpdateRoom(updatedRoom);
            }}
          >
            <input
              type="text"
              name="roomNumber"
              placeholder="Room Number"
              value={editedRoom.roomNumber}
              onChange={(e) => setEditedRoom({ ...editedRoom, roomNumber: e.target.value })}
              required
            />
            <div>
              <label>
                Room Type:
                <select
                  name="roomType"
                  value={editedRoom.roomType}
                  onChange={(e) => setEditedRoom({ ...editedRoom, roomType: e.target.value })}
                  required>
                  <option value="Single">Single</option>
                  <option value="Double">Double</option>
                  <option value="Suite">Suite</option>
                </select>
              </label>
            </div>
            <button type="submit">Update Room</button>
          </form>
        </div>
      )}

{currentGuest && (
  <div className="add-edit-guest">
    <h3>Edit Guest</h3>
    <form
      onSubmit={(e) => {
        e.preventDefault();
        const updatedGuest = {
          passNumber: editedGuest.passNumber,
          firstname: editedGuest.firstname,
          lastname: editedGuest.lastname,
          phoneNumber: editedGuest.phoneNumber,
          roomNumber: editedGuest.roomNumber,
        };
        handleUpdateGuest(updatedGuest);
      }}
    >
      <input
        type="text"
        name="passNumber"
        placeholder="Passport Number"
        value={editedGuest.passNumber}
        onChange={(e) => setEditedGuest({ ...editedGuest, passNumber: e.target.value })}
        required
      />
      <div>
        <label>
          First Name:
          <input
            type="text"
            name="firstname"
            value={editedGuest.firstname}
            onChange={(e) => setEditedGuest({ ...editedGuest, firstname: e.target.value })}
            required
          />
        </label>
      </div>
      <div>
        <label>
          Last Name:
          <input
            type="text"
            name="lastname"
            value={editedGuest.lastname}
            onChange={(e) => setEditedGuest({ ...editedGuest, lastname: e.target.value })}
            required
          />
        </label>
      </div>
      <div>
        <label>
          Phone Number:
          <input
            type="text"
            name="phoneNumber"
            value={editedGuest.phoneNumber}
            onChange={(e) => setEditedGuest({ ...editedGuest, phoneNumber: e.target.value })}
            required
          />
        </label>
      </div>
      <div>
        <label>
          Room Number:
          <input
            type="text"
            name="roomNumber"
            value={editedGuest.roomNumber}
            onChange={(e) => setEditedGuest({ ...editedGuest, roomNumber: e.target.value })}
            required
          />
        </label>
      </div>
      <button type="submit">Update Guest</button>
    </form>
  </div>
)}

    </div>
  );
};

export default TablesPage;