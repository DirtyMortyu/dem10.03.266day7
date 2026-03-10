-- MySQL dump 10.13  Distrib 8.0.38, for Win64 (x86_64)
--
-- Host: 91.222.238.6    Database: dem05.03.26
-- ------------------------------------------------------
-- Server version	8.0.45-0ubuntu0.22.04.1

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `Role`
--

DROP TABLE IF EXISTS `Role`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Role` (
  `idRole` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`idRole`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Role`
--

LOCK TABLES `Role` WRITE;
/*!40000 ALTER TABLE `Role` DISABLE KEYS */;
INSERT INTO `Role` VALUES (1,'Менеджер'),(2,'Мастер'),(3,'Оператор'),(4,'Заказчик');
/*!40000 ALTER TABLE `Role` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Status`
--

DROP TABLE IF EXISTS `Status`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Status` (
  `idStatus` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`idStatus`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Status`
--

LOCK TABLES `Status` WRITE;
/*!40000 ALTER TABLE `Status` DISABLE KEYS */;
INSERT INTO `Status` VALUES (1,'Новая заявка'),(2,'В процессе ремонта'),(3,'Готова к выдаче');
/*!40000 ALTER TABLE `Status` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `comment`
--

DROP TABLE IF EXISTS `comment`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `comment` (
  `idcomment` int NOT NULL AUTO_INCREMENT,
  `message` varchar(45) NOT NULL,
  `id_master` int NOT NULL,
  `id_request` int NOT NULL,
  PRIMARY KEY (`idcomment`),
  KEY `id_master_idx` (`id_master`),
  KEY `id_req_idx` (`id_request`),
  CONSTRAINT `id_req` FOREIGN KEY (`id_request`) REFERENCES `reguest` (`idreguest`),
  CONSTRAINT `id_user` FOREIGN KEY (`id_master`) REFERENCES `user` (`iduser`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `comment`
--

LOCK TABLES `comment` WRITE;
/*!40000 ALTER TABLE `comment` DISABLE KEYS */;
INSERT INTO `comment` VALUES (1,'Интересно...',2,1),(2,'Будем разбираться!',3,2),(3,'Сделаем всё на высшем уровне!',3,3);
/*!40000 ALTER TABLE `comment` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orgTechType`
--

DROP TABLE IF EXISTS `orgTechType`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orgTechType` (
  `idorgTechType` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`idorgTechType`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orgTechType`
--

LOCK TABLES `orgTechType` WRITE;
/*!40000 ALTER TABLE `orgTechType` DISABLE KEYS */;
INSERT INTO `orgTechType` VALUES (1,'Компьютер'),(2,'Ноутбук'),(3,'Принтер');
/*!40000 ALTER TABLE `orgTechType` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `problemDescryption`
--

DROP TABLE IF EXISTS `problemDescryption`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `problemDescryption` (
  `idproblemDescryption` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`idproblemDescryption`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `problemDescryption`
--

LOCK TABLES `problemDescryption` WRITE;
/*!40000 ALTER TABLE `problemDescryption` DISABLE KEYS */;
INSERT INTO `problemDescryption` VALUES (1,'Перестал работать'),(2,'Выключается');
/*!40000 ALTER TABLE `problemDescryption` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `reguest`
--

DROP TABLE IF EXISTS `reguest`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `reguest` (
  `idreguest` int NOT NULL AUTO_INCREMENT,
  `startDate` date NOT NULL,
  `id_orgTechType` int NOT NULL,
  `Model` varchar(45) NOT NULL,
  `id_problemDescryption` int NOT NULL,
  `id_Status` int NOT NULL,
  `completionDate` date DEFAULT NULL,
  `repairParts` varchar(45) DEFAULT NULL,
  `id_master` int DEFAULT NULL,
  `id_client` int NOT NULL,
  PRIMARY KEY (`idreguest`),
  KEY `orgTechType_idx` (`id_orgTechType`),
  KEY `problem_idx` (`id_problemDescryption`),
  KEY `id_status_idx` (`id_Status`),
  KEY `id_master_idx` (`id_master`),
  KEY `id_client_idx` (`id_client`),
  CONSTRAINT `id_client` FOREIGN KEY (`id_client`) REFERENCES `user` (`iduser`),
  CONSTRAINT `id_master` FOREIGN KEY (`id_master`) REFERENCES `user` (`iduser`),
  CONSTRAINT `id_status` FOREIGN KEY (`id_Status`) REFERENCES `Status` (`idStatus`),
  CONSTRAINT `orgTechType` FOREIGN KEY (`id_orgTechType`) REFERENCES `orgTechType` (`idorgTechType`),
  CONSTRAINT `problem` FOREIGN KEY (`id_problemDescryption`) REFERENCES `problemDescryption` (`idproblemDescryption`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `reguest`
--

LOCK TABLES `reguest` WRITE;
/*!40000 ALTER TABLE `reguest` DISABLE KEYS */;
INSERT INTO `reguest` VALUES (1,'2023-06-06',1,'DEXP Aquilon O286',1,2,NULL,NULL,2,7),(2,'2023-05-05',1,'DEXP Atlas H388',1,2,NULL,NULL,3,8),(3,'2022-07-07',2,'MSI GF76 Katana 11UC-879XRU черный',2,3,'2023-01-01',NULL,3,9),(4,'2023-08-02',2,'MSI Modern 15 B12M-211RU черный',2,1,NULL,NULL,NULL,8),(5,'2023-08-02',3,'HP LaserJet Pro M404dn',1,1,NULL,NULL,NULL,9);
/*!40000 ALTER TABLE `reguest` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `user`
--

DROP TABLE IF EXISTS `user`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `user` (
  `iduser` int NOT NULL AUTO_INCREMENT,
  `fio` varchar(100) NOT NULL,
  `phone` bigint NOT NULL,
  `login` varchar(45) NOT NULL,
  `password` varchar(45) NOT NULL,
  `id_type` int NOT NULL,
  PRIMARY KEY (`iduser`),
  KEY `id_type_idx` (`id_type`),
  CONSTRAINT `id_type` FOREIGN KEY (`id_type`) REFERENCES `Role` (`idRole`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `user`
--

LOCK TABLES `user` WRITE;
/*!40000 ALTER TABLE `user` DISABLE KEYS */;
INSERT INTO `user` VALUES (1,'Носов Иван Михайлович',89210563128,'login1','pass1',1),(2,'Ильин Александр Андреевич',89535078985,'login2','pass2',2),(3,'Никифоров Иван Дмитриевич',89210673849,'login3','pass3',2),(4,'Елисеев Артём Леонидович',89990563748,'login4','pass4',3),(5,'Титов Сергей Кириллович',89994563847,'login5','pass5',3),(6,'Григорьев Семён Викторович',89219567849,'login11','pass11',4),(7,'Сорокин Дмитрий Ильич',89219567841,'login12','pass12',4),(8,'Белоусов Егор Ярославович',89219567842,'login13','pass13',4),(9,'Суслов Михаил Александрович',89219567843,'login14','pass14',4),(10,'Васильев Вячеслав Александрович',89219567844,'login15','pass15',2),(11,'1',11111111111,'1','1',1);
/*!40000 ALTER TABLE `user` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping events for database 'dem05.03.26'
--

--
-- Dumping routines for database 'dem05.03.26'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-03-06 22:40:37
