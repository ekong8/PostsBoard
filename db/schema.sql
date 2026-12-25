-- PostsBoard 테이블. 빈 데이터베이스에서 한 번만 실행합니다.
-- Migrations 폴더의 최종 결과와 같은 구조이며, 이메일 중복을 막는 고유 인덱스를 더했습니다.

CREATE TABLE `PostCategories` (
  `CategoryID` INT NOT NULL AUTO_INCREMENT,
  `CategoryName` VARCHAR(100) NOT NULL,
  PRIMARY KEY (`CategoryID`)
);

CREATE TABLE `Users` (
  `UserID` INT NOT NULL AUTO_INCREMENT,
  `UserName` VARCHAR(255) NOT NULL,
  `FullName` VARCHAR(100) NOT NULL,
  `Password` VARCHAR(255) NOT NULL,
  PRIMARY KEY (`UserID`),
  UNIQUE KEY `UX_Users_UserName` (`UserName`)
);

CREATE TABLE `Posts` (
  `PostID` INT NOT NULL AUTO_INCREMENT,
  `Title` TEXT NOT NULL,
  `Content` TEXT NOT NULL,
  `Views` INT NOT NULL DEFAULT 0,
  `Likes` INT NOT NULL DEFAULT 0,
  `PostedDate` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `LastUpdatedDate` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `UserID` INT NOT NULL,
  `CategoryID` INT NOT NULL,
  PRIMARY KEY (`PostID`),
  CONSTRAINT `FK_Posts_Users` FOREIGN KEY (`UserID`) REFERENCES `Users` (`UserID`) ON DELETE CASCADE,
  CONSTRAINT `FK_Posts_Categories` FOREIGN KEY (`CategoryID`) REFERENCES `PostCategories` (`CategoryID`) ON DELETE CASCADE
);

CREATE TABLE `Comments` (
  `CommentID` INT NOT NULL AUTO_INCREMENT,
  `Content` TEXT NOT NULL,
  `Likes` INT NOT NULL DEFAULT 0,
  `CommentedDate` DATETIME(6) NOT NULL,
  `LastUpdatedDate` DATETIME(6) NOT NULL,
  `UserID` INT NOT NULL,
  `PostID` INT NOT NULL,
  PRIMARY KEY (`CommentID`),
  CONSTRAINT `FK_Comments_Users` FOREIGN KEY (`UserID`) REFERENCES `Users` (`UserID`) ON DELETE CASCADE,
  CONSTRAINT `FK_Comments_Posts` FOREIGN KEY (`PostID`) REFERENCES `Posts` (`PostID`) ON DELETE CASCADE
);

CREATE TABLE `PostTags` (
  `TagID` INT NOT NULL AUTO_INCREMENT,
  `TagName` VARCHAR(100) NULL,
  PRIMARY KEY (`TagID`)
);

CREATE TABLE `PostTagAssignments` (
  `PostID` INT NOT NULL,
  `TagID` INT NOT NULL,
  `PostID1` INT NULL,
  `TagID1` INT NULL,
  PRIMARY KEY (`PostID`, `TagID`),
  CONSTRAINT `FK_Assign_Posts` FOREIGN KEY (`PostID`) REFERENCES `Posts` (`PostID`) ON DELETE CASCADE,
  CONSTRAINT `FK_Assign_Tags` FOREIGN KEY (`TagID`) REFERENCES `PostTags` (`TagID`) ON DELETE CASCADE,
  CONSTRAINT `FK_Assign_Posts1` FOREIGN KEY (`PostID1`) REFERENCES `Posts` (`PostID`),
  CONSTRAINT `FK_Assign_Tags1` FOREIGN KEY (`TagID1`) REFERENCES `PostTags` (`TagID`)
);
