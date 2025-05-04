USE bibliotheque

CREATE TABLE [dbo].[USER](
    [ID_USER] INT IDENTITY(1,1) PRIMARY KEY,
    [USERNAME] NVARCHAR(50) NOT NULL,
    [PASSWORD] NVARCHAR(50) NOT NULL
);
INSERT INTO [dbo].[USER] (USERNAME, PASSWORD) VALUES ('admin', 'admin');


-- Create LIVRE table with a foreign key reference to CATEGORIE
CREATE TABLE LIVRE(
    ID_LIVRE INT IDENTITY(1,1) PRIMARY KEY,
    TITRE NVARCHAR(50),
    AUTEUR NVARCHAR(50),
    ID_CATEGORIE INT,
    FOREIGN KEY (ID_CATEGORIE) REFERENCES CATEGORIE(ID_CATEGORIE)
);
-- Insert into LIVRE
INSERT INTO LIVRE (TITRE, AUTEUR, ID_CATEGORIE)
VALUES 
('The Great Gatsby', 'F. Scott Fitzgerald', 1),
('To Kill a Mockingbird', 'Harper Lee', 4),
('1984', 'George Orwell', 3),
('Pride and Prejudice', 'Jane Austen', 1),
('The Catcher in the Rye', 'J.D. Salinger', 2),
('The Hobbit', 'J.R.R. Tolkien', 3),
('Moby-Dick', 'Herman Melville', 4),
('War and Peace', 'Leo Tolstoy', 2),
('The Odyssey', 'Homer', 3),
('Crime and Punishment', 'Fyodor Dostoevsky', 4);
select * from LIVRE
-- Step 2: Recreate the ETUDIANT table with the ID_ETUDIANT column set to auto-increment

CREATE TABLE ETUDIANT (
    ID_ETUDIANT INT IDENTITY(1,1) PRIMARY KEY,
    ID_FILIERE INT,
    FOREIGN KEY (ID_FILIERE) REFERENCES FILIERE(ID_FILIERE),
    NOM_ETUDIANT NVARCHAR(50),
    PRENOM_ETUDIANT NVARCHAR(50),
    TELEPHONE NVARCHAR(15)
);

SELECT * FROM ETUDIANT 

CREATE TABLE FILIERE(
    ID_FILIERE INT IDENTITY(1,1) PRIMARY KEY,
    FILIERE NVARCHAR(50)
);


INSERT INTO FILIERE(FILIERE )
VALUES ('CPI'),
       ('Génie informatique'),
       ('Informatique et Gestion'),
       ('Génie des systèmes industriels');
SELECT ID_FILIERE, FILIERE FROM FILIERE

-- Insert into ETUDIANT
INSERT INTO ETUDIANT (NOM_ETUDIANT, PRENOM_ETUDIANT, TELEPHONE)
VALUES ('John', 'Doe', '1234567890'),
       ('Jane', 'Smith', '0987654321'),
       ('Alice', 'Johnson', '5551234567'),
       ('Bob', 'Williams', '5559876543'),
       ('Charlie', 'Brown', '5555555555');
SELECT * FROM ETUDIANT

-- Create EMPRUNT table
CREATE TABLE EMPRUNT(
    ID_EMPRUNT INT IDENTITY(1,1) PRIMARY KEY,
    ID_Livre INT,
    ID_ETUDIANT INT,
    Date_Emprunt DATE,
    Date_Retour DATE,
    Statut  BIT,
    FOREIGN KEY (ID_Livre) REFERENCES LIVRE(ID_LIVRE),
    FOREIGN KEY (ID_ETUDIANT) REFERENCES ETUDIANT(ID_ETUDIANT)
);
select * from EMPRUNT;
INSERT INTO EMPRUNT ( ID_LIVRE, ID_ETUDIANT, Date_Emprunt, Date_Retour, Statut) VALUES 
( 1, 1, '2024-05-20', '2024-06-27', 'Returned'),
( 6, 2, '2024-05-21', '2024-06-28', 'Returned'),
( 3, 3, '2024-05-22', '2024-06-29', 'Borrowed'),
( 4, 4, '2024-05-23', '2024-06-30', 'Borrowed'),
( 5, 8, '2024-05-24', '2024-06-30', 'Returned');



-- Create CATEGORIE table
CREATE TABLE CATEGORIE(
    ID_CATEGORIE INT IDENTITY(1,1) PRIMARY KEY,
    NOM_CATEGORIE NVARCHAR(50)
);
-- Insert into CATEGORIE
INSERT INTO CATEGORIE (NOM_CATEGORIE)
VALUES ('Roman'),
        ('Science Fiction'),
        ('Thriller'),
        ('Mystery');


-- Create AUTEUR table
CREATE TABLE AUTEUR(
    ID_AUTEUR INT PRIMARY KEY,
    NOM_AUTEUR NVARCHAR(50)
);

-- Create EXEMPLAIRE table
CREATE TABLE EXEMPLAIRE(
    ID_EXEMPLAIRE INT PRIMARY KEY,
    ID_LIVRE INT,
    DISPONIBLE BIT,
    FOREIGN KEY (ID_LIVRE) REFERENCES LIVRE(ID_LIVRE)
);


-- create table historique
CREATE TABLE historique (
    ID int IDENTITY(1,1) PRIMARY KEY,
    UserID int,
    Operation nvarchar(255),
    OperationDate datetime,
    Details nvarchar(max)
);
-- get data from historique
SELECT * FROM historique;