import Dashboard from './pages/Dashboard';
import './App.css'; // Importujesz style, jeśli chcesz ich używać

function App() {
  return (
    <div className="App">
      <header style={{ background: '#282c34', padding: '10px', color: 'white' }}>
        <h1>Moja Aplikacja Cloud - Artefakt 03</h1>
      </header>
      <main>
        <Dashboard />
      </main>
    </div>
  );
}

export default App;