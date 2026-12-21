
# 数据库
```

use master;
GO

CREATE DATABASE EastrongDb
ON PRIMARY (
NAME='EastrongDb.MDF',
FILENAME='D:\\Program Files\\Microsoft SQL Server\\MSSQL16.MSSQLSERVER\\MSSQL\\DATA\\EastrongDb.MDF',
SIZE=16MB,
FILEGROWTH=8MB,
MAXSIZE=UNLIMITED
)
LOG ON (
NAME='EastrongDb_log.LDF',
FILENAME='D:\\Program Files\\Microsoft SQL Server\\MSSQL16.MSSQLSERVER\\MSSQL\\DATA\\EastrongDb_log.LDF',
SIZE=16MB,
FILEGROWTH=8MB,
MAXSIZE=UNLIMITED
)

SELECT t.name
FROM sys.databases t;

-- drop
use master;
go

ALTER DATABASE EastrongDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

DROP DATABASE EastrongDb;
GO

```