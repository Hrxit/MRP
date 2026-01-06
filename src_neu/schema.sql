-- =============================
-- USERS
-- =============================
CREATE TABLE IF NOT EXISTS users (
    id SERIAL PRIMARY KEY,
    username TEXT UNIQUE NOT NULL,
    password TEXT NOT NULL,

    email TEXT,
    favorite_genre TEXT,

    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- =============================
-- MEDIA
-- =============================
CREATE TABLE IF NOT EXISTS media (
    id SERIAL PRIMARY KEY,
    creator_user_id INT NOT NULL
        REFERENCES users(id) ON DELETE CASCADE,

    title TEXT NOT NULL,
    description TEXT,
    media_type TEXT NOT NULL
        CHECK (media_type IN ('movie', 'series', 'game')),

    release_year INT,
    age_restriction INT,

    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- =============================
-- MEDIA GENRES (N:M)
-- =============================
CREATE TABLE IF NOT EXISTS media_genres (
    media_id INT NOT NULL
        REFERENCES media(id) ON DELETE CASCADE,

    genre TEXT NOT NULL,

    PRIMARY KEY (media_id, genre)
);

-- =============================
-- RATINGS
-- =============================
CREATE TABLE IF NOT EXISTS ratings (
    id SERIAL PRIMARY KEY,

    media_id INT NOT NULL
        REFERENCES media(id) ON DELETE CASCADE,

    user_id INT NOT NULL
        REFERENCES users(id) ON DELETE CASCADE,

    stars INT NOT NULL
        CHECK (stars BETWEEN 1 AND 5),

    comment TEXT,
    comment_confirmed BOOLEAN NOT NULL DEFAULT FALSE,

    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,

    UNIQUE (media_id, user_id)
);

-- =============================
-- RATING LIKES
-- =============================
CREATE TABLE IF NOT EXISTS rating_likes (
    rating_id INT NOT NULL
        REFERENCES ratings(id) ON DELETE CASCADE,

    user_id INT NOT NULL
        REFERENCES users(id) ON DELETE CASCADE,

    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (rating_id, user_id)
);

-- =============================
-- FAVORITES
-- =============================
CREATE TABLE IF NOT EXISTS favorites (
    user_id INT NOT NULL
        REFERENCES users(id) ON DELETE CASCADE,

    media_id INT NOT NULL
        REFERENCES media(id) ON DELETE CASCADE,

    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (user_id, media_id)
);

-- =============================
-- INDEXES 
-- =============================
CREATE INDEX IF NOT EXISTS idx_media_title
    ON media(title);

CREATE INDEX IF NOT EXISTS idx_media_type
    ON media(media_type);

CREATE INDEX IF NOT EXISTS idx_media_release_year
    ON media(release_year);

CREATE INDEX IF NOT EXISTS idx_media_age_restriction
    ON media(age_restriction);

CREATE INDEX IF NOT EXISTS idx_ratings_media
    ON ratings(media_id);

CREATE INDEX IF NOT EXISTS idx_ratings_user
    ON ratings(user_id);

-- =============================
-- VIEWS
-- =============================


CREATE OR REPLACE VIEW media_average_rating AS
SELECT
    m.id AS media_id,
    ROUND(AVG(r.stars), 2) AS average_rating,
    COUNT(r.id) AS rating_count
FROM media m
LEFT JOIN ratings r ON r.media_id = m.id
GROUP BY m.id;


CREATE OR REPLACE VIEW leaderboard AS
SELECT
    u.id,
    u.username,
    COUNT(r.id) AS total_ratings
FROM users u
LEFT JOIN ratings r ON r.user_id = u.id
GROUP BY u.id, u.username
ORDER BY total_ratings DESC;
