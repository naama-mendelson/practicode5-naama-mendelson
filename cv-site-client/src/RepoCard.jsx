import React from 'react';

// קומפוננטה שמציגה פרטי Repository בצורה מסודרת
const RepoCard = ({ repo }) => {
    // פורמט תאריך נוח לקריאה
    const lastCommitDate = new Date(repo.lastCommitDate).toLocaleDateString();

    return (
        <div className="repo-card">
            <h3>
                <a href={repo.url} target="_blank" rel="noopener noreferrer">
                    {repo.name}
                </a>
            </h3>
            <p className="repo-description">
                {repo.description || "No description provided."}
            </p>
            <div className="repo-details">
                {/* הצגת שפת הפיתוח */}
                <span className="detail-item language">
                    <strong>Language:</strong> {repo.language || 'N/A'}
                </span>
                
                {/* הצגת כמות כוכבים */}
                <span className="detail-item stars">
                    ⭐️ {repo.stargazersCount} Stars
                </span>
                
                {/* הצגת כמות Pull Requests */}
                <span className="detail-item prs">
                    🔗 {repo.pullRequestsCount} Open PRs
                </span>
                
                {/* הצגת תאריך הקומיט האחרון */}
                <span className="detail-item date">
                    ⏱️ Last Commit: {lastCommitDate}
                </span>
            </div>
        </div>
    );
};

export default RepoCard;