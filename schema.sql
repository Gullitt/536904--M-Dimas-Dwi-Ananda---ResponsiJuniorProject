-- ============================================================
-- Developer Team Performance Tracker - PostgreSQL schema
-- 1) In pgAdmin:  CREATE DATABASE developer;
-- 2) Open Query Tool on that database and run this whole file.
-- NOTE: the skeleton repo contained no SQL, so table/column names
-- were inferred from Developer.cs and Database.cs (select_developer()).
-- ============================================================

CREATE TABLE proyek (
    id_proyek   VARCHAR(10) PRIMARY KEY,
    nama_proyek VARCHAR(50) NOT NULL
);

CREATE SEQUENCE developer_seq START 1;

CREATE TABLE developer (
    id             VARCHAR(10) PRIMARY KEY
                   DEFAULT 'DEV-' || LPAD(NEXTVAL('developer_seq')::TEXT, 3, '0'),
    nama_dev       VARCHAR(50) NOT NULL,
    status_kontrak VARCHAR(20) NOT NULL
                   CHECK (status_kontrak IN ('Permanent','Contract','Freelance','Intern')),
    fitur_selesai  INT NOT NULL DEFAULT 0 CHECK (fitur_selesai >= 0),
    jumlah_bug     INT NOT NULL DEFAULT 0 CHECK (jumlah_bug >= 0),
    id_proyek      VARCHAR(10) REFERENCES proyek(id_proyek)
);

INSERT INTO proyek (id_proyek, nama_proyek) VALUES
    ('P01', 'E-Commerce Platform'),
    ('P02', 'Mobile Banking App'),
    ('P03', 'Internal Dashboard'),
    ('P04', 'AI Chatbot');

INSERT INTO developer (nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek) VALUES
    ('Alice Johnson', 'Permanent', 14, 3, 'P01'),
    ('Budi Santoso',  'Contract',   8, 5, 'P02'),
    ('Carla Reyes',   'Freelance',  5, 1, 'P03');

-- SELECT
CREATE OR REPLACE FUNCTION select_developer()
RETURNS TABLE (
    id             VARCHAR,
    nama_dev       VARCHAR,
    status_kontrak VARCHAR,
    fitur_selesai  INT,
    jumlah_bug     INT,
    id_proyek      VARCHAR,
    nama_proyek    VARCHAR
)
LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT d.id, d.nama_dev, d.status_kontrak, d.fitur_selesai, d.jumlah_bug,
           d.id_proyek, p.nama_proyek
    FROM developer d
    LEFT JOIN proyek p ON p.id_proyek = d.id_proyek
    ORDER BY d.id;
END;
$$;

-- INSERT
CREATE OR REPLACE FUNCTION insert_developer(
    _nama VARCHAR, _status VARCHAR, _fitur INT, _bug INT, _id_proyek VARCHAR
) RETURNS INT AS $$
BEGIN
    INSERT INTO developer (nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek)
    VALUES (_nama, _status, _fitur, _bug, _id_proyek);
    RETURN 1;
EXCEPTION WHEN OTHERS THEN
    RETURN 0;
END;
$$ LANGUAGE plpgsql;

-- UPDATE
CREATE OR REPLACE FUNCTION update_developer(
    _id VARCHAR, _nama VARCHAR, _status VARCHAR, _fitur INT, _bug INT, _id_proyek VARCHAR
) RETURNS INT AS $$
BEGIN
    UPDATE developer
    SET nama_dev = _nama, status_kontrak = _status, fitur_selesai = _fitur,
        jumlah_bug = _bug, id_proyek = _id_proyek
    WHERE id = _id;
    IF NOT FOUND THEN RETURN 0; END IF;
    RETURN 1;
EXCEPTION WHEN OTHERS THEN
    RETURN 0;
END;
$$ LANGUAGE plpgsql;

-- DELETE
CREATE OR REPLACE FUNCTION delete_developer(_id VARCHAR)
RETURNS INT AS $$
BEGIN
    DELETE FROM developer WHERE id = _id;
    IF NOT FOUND THEN RETURN 0; END IF;
    RETURN 1;
EXCEPTION WHEN OTHERS THEN
    RETURN 0;
END;
$$ LANGUAGE plpgsql;
