CREATE DATABASE ContosoUniversity_dbfirst;
GO

USE ContosoUniversity_dbfirst;
GO

create table Student(
    ID int IDENTITY(1,1) PRIMARY KEY,
    LastName nvarchar(50) not null,
    FirstMidName nvarchar(50) not null,
    EnrollmentDate datetime not null
);
GO

create table Course(
    CourseID int  PRIMARY KEY,
    Title nvarchar(50) not null,
    Credits int not null
);
GO

create table Enrollment(
    EnrollmentID int IDENTITY(1,1) PRIMARY KEY,
    CourseID int not null,
    StudentID int not null,
    Grade int null,
    CONSTRAINT FK_Enrollment_Course 
    FOREIGN KEY (CourseID) 
    REFERENCES Course(CourseID),
    
    CONSTRAINT FK_Enrollment_Student 
    FOREIGN KEY (StudentID) 
    REFERENCES Student(ID)
);
GO


insert into Student(LastName, FirstMidName, EnrollmentDate) values
('Smith', 'John', GETDATE()),
('Doe', 'Jane', GETDATE()),
('Brown', 'Charlie', GETDATE()),
('Johnson', 'Emily', GETDATE()),
('Davis', 'Michael', GETDATE()),
('Wilson', 'Sarah', GETDATE()),
('Taylor', 'David', GETDATE()),
('Anderson', 'Laura', GETDATE()),
('Thomas', 'James', GETDATE()),
('Jackson', 'Olivia', GETDATE());
go



insert into Course(CourseID, Title, Credits) values
(1050, 'Mathematics', 3),
(1060, 'English', 4),
(1070, 'History', 3),
(1080, 'Science', 4),
(1090, 'Art', 2);
go



INSERT INTO Enrollment(CourseID, StudentID, Grade) VALUES
(1050, 1, 85),
(1060, 1, 90),
(1070, 2, 78),
(1080, 2, 88),
(1090, 3, 92),
(1050, 4, 80),
(1060, 4, 85),
(1070, 5, 75),
(1080, 5, 82),
(1090, 6, 95);
go

