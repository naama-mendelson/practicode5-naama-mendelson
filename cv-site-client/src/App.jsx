import { useState, useEffect } from 'react';
import './App.css';
import RepoCard from './RepoCard';

// הגדרת קבועים עבור פורט ה-API
const API_BASE_URL = 'http://localhost:5264/api/cv'; 

function App() {
  // מצב לנתונים ותצוגה
  const [repos, setRepos] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // מצב לניהול טופס החיפוש
  const [searchQuery, setSearchQuery] = useState(''); 
  const [searchLanguage, setSearchLanguage] = useState(''); 
  const [searchUsername, setSearchUsername] = useState(''); 

  // --- פונקציות שליפת נתונים ---

  // פונקציה לשליפת הפורטפוליו האישי (קריאה ראשונית)
  const fetchPortfolio = async () => { 
    setLoading(true);
    setRepos([]);
    setError(null);
    const API_URL_PORTFOLIO = `${API_BASE_URL}/repos/naama-mendelson`; 
    
    try {
      const response = await fetch(API_URL_PORTFOLIO);
      
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }
      
      const data = await response.json();
      setRepos(data);
      setError(null);

    } catch (err) {
      console.error("Failed to fetch repositories:", err);
      setError("Failed to load GitHub portfolio data.");
    } finally {
      setLoading(false);
    }
  };

  // פונקציה לטיפול בחיפוש כללי ב-GitHub
  const handleSearch = async (e) => {
    e.preventDefault(); // מונע טעינה מחדש של הדף
    setLoading(true);
    setRepos([]); // מנקה תוצאות קודמות
    setError(null); 

    // בונה את מחרוזת השאילתה (Query string)
    const params = new URLSearchParams();
    if (searchQuery) params.append('repoName', searchQuery);
    if (searchLanguage) params.append('language', searchLanguage);
    if (searchUsername) params.append('username', searchUsername);

    const searchUrl = `${API_BASE_URL}/search?${params.toString()}`;

    // אם כל שדות החיפוש ריקים, נחזיר את הפורטפוליו האישי
    if (params.toString() === '') {
        fetchPortfolio();
        return;
    }

    try {
        const response = await fetch(searchUrl);
        
        if (!response.ok) {
            // אם לא נמצאו תוצאות, זה יחזיר 404
            if (response.status === 404) {
                 setRepos([]);
                 return;
            }
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        
        const data = await response.json();
        setRepos(data);
        setError(null);

    } catch (err) {
        console.error("Failed to search repositories:", err);
        setError("Failed to perform search. Please check search parameters.");
    } finally {
        setLoading(false);
    }
  };

  // קריאה ראשונית לפורטפוליו האישי
  useEffect(() => {
    fetchPortfolio(); 
  }, []); 
  
  // --- לוגיקת הצגה ---

  let content;

  if (loading) {
    content = <p>Loading projects...</p>;
  } else if (error) {
    content = <p style={{ color: 'red' }}>Error: {error}</p>;
  } else if (repos.length === 0) {
    content = <p>No repositories found matching the criteria.</p>;
  } else {
    // מיפוי רשימת הרפואים לכרטיסים ומארגן אותם בפריסה
    content = (
      <div className="repo-list">
        {repos.map(repo => (
          // שימוש בקומפוננטה RepoCard
          <RepoCard key={repo.name} repo={repo} />
        ))}
      </div>
    );
  }
  

  return (
    <div className="App">
      <header className="App-header">
        <h1>Naama Mendelson - GitHub Portfolio</h1>
        <p>A showcase of personal and public GitHub repositories.</p>

        {/* --- טופס החיפוש --- */}
        <form onSubmit={handleSearch} className="search-form">
          <input
            type="text"
            placeholder="Repository Name (e.g. aspnetcore)"
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
          />
          <input
            type="text"
            placeholder="Language (e.g. C#)"
            value={searchLanguage}
            onChange={(e) => setSearchLanguage(e.target.value)}
          />
          <input
            type="text"
            placeholder="Username (e.g. microsoft)"
            value={searchUsername}
            onChange={(e) => setSearchUsername(e.target.value)}
          />
          <button type="submit">Search Public Repos</button>
          <button type="button" onClick={fetchPortfolio} style={{ marginLeft: '10px' }}>
            View My Portfolio
          </button>
        </form>
        
        {/* --- הצגת התוכן --- */}
        {content}
      </header>
    </div>
  );
}

export default App;