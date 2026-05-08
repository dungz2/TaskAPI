ALTER DATABASE MYTASKFLOW SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE MYTASKFLOW;
GO


CREATE DATABASE MYTASKFLOW
GO
USE MYTASKFLOW
GO

CREATE TABLE USERS
(
	ID UNIQUEIDENTIFIER PRIMARY KEY,
	EMAIL NVARCHAR(255) NOT NULL UNIQUE,
	PasswordHash NVARCHAR(500) NOT NULL,
	FULLNAME NVARCHAR(150) NOT NULL,
	GLOBAL_ROLE INT NOT NULL,
	CREATE_AT DATETIME2 NOT NULL,
	IS_ACTIVE BIT NOT NULL DEFAULT 1
)
GO
CREATE UNIQUE INDEX IX_Users_Email ON Users(Email);
GO
CREATE TABLE WORKSPACE
(
	ID UNIQUEIDENTIFIER PRIMARY KEY,
	NAME NVARCHAR(200) NOT NULL,
	OWNER_ID UNIQUEIDENTIFIER,
	CREATE_AT DATETIME2	NOT NULL,
	IS_DELETE BIT NOT NULL DEFAULT 0,
	CONSTRAINT FK_WORKSPACE_USERS FOREIGN KEY(OWNER_ID) REFERENCES USERS(ID)
)
GO
CREATE INDEX IX_Workspaces_OwnerId ON Workspace(OWNER_ID);
GO
CREATE TABLE WORKSPACE_MEMBER
(
	WORKSPACEID UNIQUEIDENTIFIER,
	USERID UNIQUEIDENTIFIER,
	ROLEINWORKSPACE	INT	NOT NULL,
	JOINEDAT DATETIME2 NOT NULL,
	CONSTRAINT PK_WORKSPACE_MEMBER PRIMARY KEY(WORKSPACEID, USERID),
	CONSTRAINT FK_WORKSPACE_MEMBER_USERS FOREIGN KEY(USERID) REFERENCES USERS(ID),
	CONSTRAINT FK_WORKSPACE_MEMBER_WORKSPACE FOREIGN KEY(WORKSPACEID) REFERENCES WORKSPACE(ID)
)
GO
CREATE TABLE TASK_ITEMS
(	
	ID UNIQUEIDENTIFIER	PRIMARY KEY,
	TITLE NVARCHAR(300) NOT NULL,
	_DESCRIPTION NVARCHAR(MAX) NULL,
	_STATUS INT NOT NULL,
	_PRIORITY INT NOT NULL,
	DUEDATE	DATETIME2 NULL,
	WORKSPACEID	UNIQUEIDENTIFIER,
	ASSIGNED_USERID UNIQUEIDENTIFIER,
	CREATE_AT DATETIME2	NOT NULL,
	UPDATE_AT DATETIME2	NULL,
	IS_DELETE BIT NOT NULL DEFAULT 0,
	CONSTRAINT FK_TASK_ITEMS_USERS FOREIGN KEY(ASSIGNED_USERID) REFERENCES USERS(ID),
	CONSTRAINT FK_TASK_ITEMS_WORKSPACE FOREIGN KEY(WORKSPACEID) REFERENCES WORKSPACE(ID)
)

--INSERT DATA
--USERS TABLE
---GLOBAL_ROLE
----1 - System Admin
----2 - User
DECLARE @admin UNIQUEIDENTIFIER = NEWID()
DECLARE @pm1 UNIQUEIDENTIFIER = NEWID()
DECLARE @pm2 UNIQUEIDENTIFIER = NEWID()
DECLARE @dev1 UNIQUEIDENTIFIER = NEWID()
DECLARE @dev2 UNIQUEIDENTIFIER = NEWID()
DECLARE @dev3 UNIQUEIDENTIFIER = NEWID()
DECLARE @dev4 UNIQUEIDENTIFIER = NEWID()
DECLARE @tester1 UNIQUEIDENTIFIER = NEWID()
DECLARE @tester2 UNIQUEIDENTIFIER = NEWID()
DECLARE @designer UNIQUEIDENTIFIER = NEWID()
DECLARE @intern UNIQUEIDENTIFIER = NEWID()
DECLARE @support UNIQUEIDENTIFIER = NEWID()

INSERT INTO USERS
(ID,EMAIL,PasswordHash,FULLNAME,GLOBAL_ROLE,CREATE_AT,IS_ACTIVE)
VALUES
(@admin,'admin@taskflow.com','hash_admin','System Admin',1,GETDATE(),1),
(@pm1,'pm1@taskflow.com','hash_pm1','Nguyen Minh Quan',2,GETDATE(),1),
(@pm2,'pm2@taskflow.com','hash_pm2','Tran Hoang Long',2,GETDATE(),1),
(@dev1,'dev1@taskflow.com','hash_dev1','Pham Tien Dung',2,GETDATE(),1),
(@dev2,'dev2@taskflow.com','hash_dev2','Le Thanh Tung',2,GETDATE(),1),
(@dev3,'dev3@taskflow.com','hash_dev3','Nguyen Anh Khoa',2,GETDATE(),1),
(@dev4,'dev4@taskflow.com','hash_dev4','Bui Gia Bao',2,GETDATE(),1),
(@tester1,'tester1@taskflow.com','hash_test1','Vo Thi Ngoc',2,GETDATE(),1),
(@tester2,'tester2@taskflow.com','hash_test2','Hoang Minh Tri',2,GETDATE(),1),
(@designer,'designer@taskflow.com','hash_design','Hoang Lan Anh',2,GETDATE(),1),
(@intern,'intern@taskflow.com','hash_intern','Nguyen Duc Minh',2,GETDATE(),1),
(@support,'support@taskflow.com','hash_support','Tran Gia Hung',2,GETDATE(),1);

--WORKSAPCE TABLE
DECLARE @ws1 UNIQUEIDENTIFIER = NEWID()
DECLARE @ws2 UNIQUEIDENTIFIER = NEWID()
DECLARE @ws3 UNIQUEIDENTIFIER = NEWID()
DECLARE @ws4 UNIQUEIDENTIFIER = NEWID()
DECLARE @ws5 UNIQUEIDENTIFIER = NEWID()

INSERT INTO WORKSPACE
(ID,NAME,OWNER_ID,CREATE_AT,IS_DELETE)
VALUES
(@ws1,'TaskFlow SaaS Platform',@admin,GETDATE(),0),
(@ws2,'Ecommerce Website',@pm1,GETDATE(),0),
(@ws3,'Mobile Banking App',@pm2,GETDATE(),0),
(@ws4,'Internal Company Tools',@admin,GETDATE(),0),
(@ws5,'Marketing Campaign System',@pm1,GETDATE(),0);

--WORKSPACE_MEMBER
--ROLE
---1 - Owner
---2 - Admin
---3 - Developer
---4 - Tester
---5 - Viewer

INSERT INTO WORKSPACE_MEMBER
(WORKSPACEID,USERID,ROLEINWORKSPACE,JOINEDAT)
VALUES

(@ws1,@admin,1,GETDATE()),
(@ws1,@dev1,3,GETDATE()),
(@ws1,@dev2,3,GETDATE()),
(@ws1,@tester1,4,GETDATE()),
(@ws1,@designer,5,GETDATE()),

(@ws2,@pm1,1,GETDATE()),
(@ws2,@dev1,3,GETDATE()),
(@ws2,@dev2,3,GETDATE()),
(@ws2,@tester1,4,GETDATE()),
(@ws2,@designer,5,GETDATE()),

(@ws3,@pm2,1,GETDATE()),
(@ws3,@dev3,3,GETDATE()),
(@ws3,@dev4,3,GETDATE()),
(@ws3,@tester2,4,GETDATE()),

(@ws4,@admin,1,GETDATE()),
(@ws4,@dev1,3,GETDATE()),
(@ws4,@dev3,3,GETDATE()),
(@ws4,@support,5,GETDATE()),

(@ws5,@pm1,1,GETDATE()),
(@ws5,@designer,5,GETDATE()),
(@ws5,@intern,5,GETDATE());

--TASK_ITEM TABLE
--STATUS
---0 - Todo
---1 - InProgress
---2 - Done
--PRIORITY
---1 - Low
---2 - Medium
---3 - High
INSERT INTO TASK_ITEMS
(ID,TITLE,_DESCRIPTION,_STATUS,_PRIORITY,DUEDATE,WORKSPACEID,ASSIGNED_USERID,CREATE_AT,UPDATE_AT,IS_DELETE)
VALUES

(NEWID(),'Design database schema','Create database design',2,3,'2026-04-01',@ws1,@dev1,GETDATE(),GETDATE(),0),
(NEWID(),'Implement JWT authentication','Add login security',1,3,'2026-04-05',@ws1,@dev1,GETDATE(),GETDATE(),0),
(NEWID(),'Create Angular dashboard','Build dashboard UI',0,2,'2026-04-10',@ws1,@dev2,GETDATE(),NULL,0),
(NEWID(),'Setup CI/CD pipeline','Setup deployment',0,1,'2026-04-12',@ws1,@dev3,GETDATE(),NULL,0),
(NEWID(),'Create notification service','Realtime notifications',0,2,'2026-04-15',@ws1,@dev2,GETDATE(),NULL,0),

(NEWID(),'Design product page','Ecommerce UI',1,2,'2026-04-03',@ws2,@designer,GETDATE(),GETDATE(),0),
(NEWID(),'Implement cart API','Shopping cart logic',0,3,'2026-04-04',@ws2,@dev1,GETDATE(),NULL,0),
(NEWID(),'Payment integration','Stripe integration',0,3,'2026-04-07',@ws2,@dev2,GETDATE(),NULL,0),
(NEWID(),'Product search feature','Search feature',0,2,'2026-04-10',@ws2,@dev1,GETDATE(),NULL,0),
(NEWID(),'Bug fix checkout','Fix checkout error',0,3,'2026-04-01',@ws2,@dev2,GETDATE(),NULL,0),

(NEWID(),'Mobile login API','Banking login',2,3,'2026-03-28',@ws3,@dev3,GETDATE(),GETDATE(),0),
(NEWID(),'Transfer money API','Transfer logic',1,3,'2026-04-01',@ws3,@dev4,GETDATE(),GETDATE(),0),
(NEWID(),'Transaction history','History feature',0,2,'2026-04-02',@ws3,@dev3,GETDATE(),NULL,0),
(NEWID(),'Security audit','Security review',0,3,'2026-04-08',@ws3,@tester2,GETDATE(),NULL,0),
(NEWID(),'Add biometric login','Fingerprint login',0,3,'2026-04-15',@ws3,@dev4,GETDATE(),NULL,0),

(NEWID(),'Employee management module','HR system',0,2,'2026-04-05',@ws4,@dev1,GETDATE(),NULL,0),
(NEWID(),'Leave request workflow','Leave management',0,1,'2026-04-10',@ws4,@dev3,GETDATE(),NULL,0),
(NEWID(),'Report dashboard','Company report',0,2,'2026-04-12',@ws4,@dev1,GETDATE(),NULL,0),
(NEWID(),'Role permission system','RBAC system',0,3,'2026-04-22',@ws4,@dev3,GETDATE(),NULL,0),

(NEWID(),'Marketing landing page','Campaign landing page',0,2,'2026-04-01',@ws5,@designer,GETDATE(),NULL,0),
(NEWID(),'SEO optimization','Improve ranking',0,1,'2026-04-15',@ws5,@intern,GETDATE(),NULL,0),
(NEWID(),'Email campaign','Marketing automation',0,2,'2026-04-20',@ws5,@intern,GETDATE(),NULL,0),
(NEWID(),'Campaign analytics','Analyze campaign results',0,2,'2026-04-25',@ws5,@intern,GETDATE(),NULL,0),
(NEWID(),'Marketing dashboard','Campaign dashboard',0,2,'2026-04-28',@ws5,@designer,GETDATE(),NULL,0)

SELECT * FROM USERS
SELECT * FROM WORKSPACE
SELECT * FROM WORKSPACE_MEMBER
SELECT * FROM TASK_ITEMS