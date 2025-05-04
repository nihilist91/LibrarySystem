-- Active: 1746291052351@@127.0.0.1@3306


CREATE TABLE Books (
    BookID INT PRIMARY KEY IDENTITY,
    Title NVARCHAR(255) NOT NULL,
    Author NVARCHAR(255),
    ISBN NVARCHAR(20),
    PublishedYear INT,
    Genre NVARCHAR(100),
    Status NVARCHAR(20) DEFAULT 'Available'
);


CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY,
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    Email NVARCHAR(255),
    PhoneNumber NVARCHAR(20)
);


CREATE TABLE Transactions (
    TransactionID INT PRIMARY KEY IDENTITY,
    BookID INT,
    UserID INT,
    BorrowDate DATE,
    ReturnDate DATE,
    FOREIGN KEY (BookID) REFERENCES Books(BookID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);


INSERT INTO Books (Title, Author, ISBN, PublishedYear, Genre) 
VALUES ('The Great Gatsby', 'F. Scott Fitzgerald', '9780743273565', 1925, 'Novel');

INSERT INTO Users (FirstName, LastName, Email, PhoneNumber) 
VALUES ('John', 'Doe', 'john.doe@example.com', '1234567890');

Use LibraryManagement;
select * from Books;
select * from Users;


CREATE LOGIN admin WITH PASSWORD = 'admin';

CREATE USER admin FOR LOGIN admin;

EXEC sp_addrolemember N'db_datareader', N'admin';
EXEC sp_addrolemember N'db_datawriter', N'admin';