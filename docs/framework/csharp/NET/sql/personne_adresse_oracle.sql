-- Démonstration 1-N : Personne / Adresse
-- Exécution recommandée avec l'utilisateur configuré dans appsettings.json

BEGIN
  EXECUTE IMMEDIATE 'DROP TABLE adresse CASCADE CONSTRAINTS';
EXCEPTION WHEN OTHERS THEN
  IF SQLCODE != -942 THEN RAISE; END IF;
END;
/

BEGIN
  EXECUTE IMMEDIATE 'DROP TABLE personne CASCADE CONSTRAINTS';
EXCEPTION WHEN OTHERS THEN
  IF SQLCODE != -942 THEN RAISE; END IF;
END;
/

BEGIN
  EXECUTE IMMEDIATE 'DROP SEQUENCE seq_personne';
EXCEPTION WHEN OTHERS THEN
  IF SQLCODE != -2289 THEN RAISE; END IF;
END;
/

BEGIN
  EXECUTE IMMEDIATE 'DROP SEQUENCE seq_adresse';
EXCEPTION WHEN OTHERS THEN
  IF SQLCODE != -2289 THEN RAISE; END IF;
END;
/

CREATE TABLE personne (
  id  VARCHAR2(20) PRIMARY KEY,
  nom VARCHAR2(200) NOT NULL
);

CREATE TABLE adresse (
  id          VARCHAR2(20) PRIMARY KEY,
  id_personne VARCHAR2(20) NOT NULL,
  adresse     VARCHAR2(300) NOT NULL,
  CONSTRAINT fk_adresse_personne
    FOREIGN KEY (id_personne) REFERENCES personne(id)
);

CREATE INDEX idx_adresse_personne ON adresse(id_personne);

CREATE SEQUENCE seq_personne START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE seq_adresse START WITH 1 INCREMENT BY 1 NOCACHE;

-- makePK() reçoit "P" + seq_personne.nextval sur 6 chiffres.
-- Les mêmes noms sont utilisés par les modèles C# Personne et Adresse.
