INSERT INTO users (
    id,
    name,
    email,
    password_hash
)
VALUES
(
    gen_random_uuid(),
    'Admin User',
    'admin@taskmanager.com',
    '$2a$11$ofqBb5QiU0x5Sdn5AocEPul.iyONeKfK2QPOhXMmIeZRDTidRWDAq'
),
(
    gen_random_uuid(),
    'John Doe',
    'john@taskmanager.com',
    '$2a$11$ofqBb5QiU0x5Sdn5AocEPul.iyONeKfK2QPOhXMmIeZRDTidRWDAq'
);