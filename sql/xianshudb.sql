/*
 Navicat Premium Data Transfer

 Source Server         : localhost
 Source Server Type    : MySQL
 Source Server Version : 50727
 Source Host           : localhost:3306
 Source Schema         : xianshudb

 Target Server Type    : MySQL
 Target Server Version : 50727
 File Encoding         : 65001

 Date: 15/01/2026 18:20:58
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for barcode
-- ----------------------------
DROP TABLE IF EXISTS `barcode`;
CREATE TABLE `barcode`  (
  `Id` bigint(11) NOT NULL AUTO_INCREMENT COMMENT '主键ID',
  `Name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '名称',
  `ParameterId` bigint(20) NULL DEFAULT NULL COMMENT '参数id',
  `RoofCode` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '顶棚代号',
  `FactoryCode` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '工厂代号',
  `ProductCode` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '产品代号',
  `CertNo` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '行驶认证号',
  `CameraProgram` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '相机程序（如：J01有窗）',
  `CreateTime` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
  `UpdateTime` datetime NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP COMMENT '更新时间',
  `IsDeleted` bit(1) NULL DEFAULT NULL COMMENT '是否删除',
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `idx_ProductCode`(`ProductCode`) USING BTREE,
  INDEX `idx_CertNo`(`CertNo`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 13 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '基础配置信息表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of barcode
-- ----------------------------
INSERT INTO `barcode` VALUES (1, '18C 867 501A', 1, '686', '4ES', 'D', 'FH18GV02', 'J01有窗', '2026-01-14 10:49:00', '2026-01-14 19:24:10', b'0');
INSERT INTO `barcode` VALUES (2, 'b1', 1, '11', '22', '33', '44', '', '2026-01-14 11:54:29', '2026-01-14 17:09:51', NULL);
INSERT INTO `barcode` VALUES (3, 'b2', 1, 'a', 'b', 'c', 'd', '', '2026-01-14 11:57:23', '2026-01-14 17:09:52', NULL);
INSERT INTO `barcode` VALUES (4, 'b3', 1, 'a1', '', '', '', 'J01无窗', '2026-01-14 11:58:26', '2026-01-14 23:59:26', b'0');
INSERT INTO `barcode` VALUES (5, 'b4', 1, 'a2', '9', '8', '7', 'J01有窗', '2026-01-14 12:08:53', '2026-01-14 17:09:53', b'0');
INSERT INTO `barcode` VALUES (6, 'b5', 1, 'a3', '', '', '', '', '2026-01-14 12:09:30', '2026-01-14 17:09:53', NULL);
INSERT INTO `barcode` VALUES (7, 'b6', 1, 'a4', '', '', '', 'J01有窗', '2026-01-14 12:15:32', '2026-01-14 17:09:53', NULL);
INSERT INTO `barcode` VALUES (8, 'b7', 1, 'a5', '', '', '', 'J01有窗', '2026-01-14 12:18:41', '2026-01-14 17:09:54', NULL);
INSERT INTO `barcode` VALUES (9, 'b8', 1, 'a6', '', '', '', 'J01有窗', '2026-01-14 12:21:01', '2026-01-14 17:09:55', NULL);
INSERT INTO `barcode` VALUES (10, 'b10', 1, 'a7', '', '', '', 'J01有窗', '2026-01-14 12:24:23', '2026-01-14 17:09:55', NULL);
INSERT INTO `barcode` VALUES (12, 'A4l', 4, '100', '300', '500', '700', 'J01无窗', '2026-01-15 16:26:40', '0001-01-01 00:00:00', b'0');

-- ----------------------------
-- Table structure for businesslog
-- ----------------------------
DROP TABLE IF EXISTS `businesslog`;
CREATE TABLE `businesslog`  (
  `Id` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `BusinessId` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '业务编号',
  `Log` text CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL COMMENT '日志',
  `Remark` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '备注',
  `CreateTime` datetime NULL DEFAULT NULL COMMENT '创建时间',
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '业务日志表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of businesslog
-- ----------------------------
INSERT INTO `businesslog` VALUES ('418f71e0edc64d8fbbe0888e8a5e0641', '5f3daf1e0e6d4c96b04d34316db38c20', '指令ID：2026-01-15 00:45:21，_cameraIp：127.0.0.1，_cameraPort：8001，_maxWaitTimeMs：3000，cameraCode：TC02#；TCP通讯异常：由于目标计算机积极拒绝，无法连接。 [::ffff:127.0.0.1]:8001；TCP连接已释放；', NULL, '2026-01-15 00:21:47');
INSERT INTO `businesslog` VALUES ('460e6f2f10c44ad181ef7b2633bf4c86', 'f77225bcfc8c4a0d9d7779f56ece56d9', '指令ID：2026-01-13 13:22:52，_cameraIp：127.0.0.1，_cameraPort：8001，_maxWaitTimeMs：3000，cameraCode：TC02#；TCP通讯异常：由于目标计算机积极拒绝，无法连接。 [::ffff:127.0.0.1]:8001；TCP连接已释放；', NULL, '2026-01-13 13:52:28');
INSERT INTO `businesslog` VALUES ('57e91107aa69492999fc0cc5637efb18', 'd807b757bc7f40f28a6326c3275595bb', '指令ID：2026-01-13 17:48:50，_cameraIp：127.0.0.1，_cameraPort：8000，_maxWaitTimeMs：3000，cameraCode：TC01#；TCP通讯异常：由于目标计算机积极拒绝，无法连接。 [::ffff:127.0.0.1]:8000；TCP连接已释放；', NULL, '2026-01-13 17:50:51');
INSERT INTO `businesslog` VALUES ('6ed4639fde8d4ef7b54f8b6dab55f799', '8260ed4471604f179a6824459e027967', '指令ID：2026-01-15 01:30:23，_cameraIp：127.0.0.1，_cameraPort：8000，_maxWaitTimeMs：3000，cameraCode：TC01#；TCP通讯异常：由于目标计算机积极拒绝，无法连接。 [::ffff:127.0.0.1]:8000；TCP连接已释放；', NULL, '2026-01-15 01:23:33');
INSERT INTO `businesslog` VALUES ('a408f9bf81534c6794caeccccf40192d', '56f9b0e6f2fc4fa8bc1af54208a814a8', '指令ID：2026-01-14 16:21:53，_cameraIp：127.0.0.1，_cameraPort：8001，_maxWaitTimeMs：3000，cameraCode：TC02#；TCP通讯异常：由于目标计算机积极拒绝，无法连接。 [::ffff:127.0.0.1]:8001；TCP连接已释放；;指令ID：2026-01-14 16:21:53，_cameraIp：127.0.0.1，_cameraPort：8000，_maxWaitTimeMs：3000，cameraCode：TC01#；TCP通讯异常：由于目标计算机积极拒绝，无法连接。 [::ffff:127.0.0.1]:8000；TCP连接已释放；', NULL, '2026-01-14 16:53:24');
INSERT INTO `businesslog` VALUES ('ae310bbb414240458f42073d2c1b3416', '1e23b5257287406ebc969a260e38f06b', '指令ID：2026-01-15 00:09:23，_cameraIp：127.0.0.1，_cameraPort：8000，_maxWaitTimeMs：3000，cameraCode：TC01#；TCP通讯异常：由于目标计算机积极拒绝，无法连接。 [::ffff:127.0.0.1]:8000；TCP连接已释放；;指令ID：2026-01-15 00:09:23，_cameraIp：127.0.0.1，_cameraPort：8001，_maxWaitTimeMs：3000，cameraCode：TC02#；TCP通讯异常：由于目标计算机积极拒绝，无法连接。 [::ffff:127.0.0.1]:8001；TCP连接已释放；', NULL, '2026-01-15 00:23:12');
INSERT INTO `businesslog` VALUES ('cc6281e30e3a49d2987099b53f16639b', '11', '{\"Name\":\"b11\",\"RoofCode\":\"a8\",\"FactoryCode\":\"\",\"ProductCode\":\"\",\"CertNo\":\"\",\"CameraProgram\":\"J01有窗\",\"Id\":11,\"CreateTime\":\"2026-01-14T12:29:00\",\"UpdateTime\":\"0001-01-01T00:00:00\",\"IsDeleted\":false}', 'Delete', '2026-01-14 14:04:42');

-- ----------------------------
-- Table structure for parameter
-- ----------------------------
DROP TABLE IF EXISTS `parameter`;
CREATE TABLE `parameter`  (
  `Id` bigint(11) NOT NULL AUTO_INCREMENT COMMENT '主键ID',
  `HarnessName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '线束名称',
  `Spec` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '规格',
  `CameraStatus` tinyint(4) NOT NULL DEFAULT 0 COMMENT '相机状态（0:关闭, 1:开启）',
  `DrvVanityCurrUp` decimal(10, 4) NULL DEFAULT NULL COMMENT '主驾化妆灯电流上限(uA)',
  `DrvVanityCurrLow` decimal(10, 4) NULL DEFAULT NULL COMMENT '主驾化妆灯电流下限(uA)',
  `DrvSensorResUp` decimal(10, 4) NULL DEFAULT NULL COMMENT '主驾传感器电阻上限(kΩ)',
  `DrvSensorResLow` decimal(10, 4) NULL DEFAULT NULL COMMENT '主驾传感器电阻下限(kΩ)',
  `DrvReadingCurrUp` decimal(10, 4) NULL DEFAULT NULL COMMENT '主驾阅读灯电流上限(mA)',
  `DrvReadingCurrLow` decimal(10, 4) NULL DEFAULT NULL COMMENT '主驾阅读灯电流下限(mA)',
  `PassVanityCurrUp` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾化妆灯电流上限(uA)',
  `PassVanityCurrLow` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾化妆灯电流下限(uA)',
  `PassSensorResUp` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾传感器电阻上限(kΩ)',
  `PassSensorResLow` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾传感器电阻下限(kΩ)',
  `PassReadingCurrUp` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾阅读灯电流上限(mA)',
  `PassReadingCurrLow` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾阅读灯电流下限(mA)',
  `PassUsbResUp` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾USB模块电阻上限(kΩ)',
  `PassUsbResLow` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾USB模块电阻下限(kΩ)',
  `CreateTime` datetime NOT NULL COMMENT '创建时间',
  `UpdateTime` datetime NULL DEFAULT NULL COMMENT '更新时间',
  `IsDeleted` bit(1) NULL DEFAULT NULL COMMENT '是否删除',
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `idx_HarnessName`(`HarnessName`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 5 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '线束配置表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of parameter
-- ----------------------------
INSERT INTO `parameter` VALUES (1, '1', '2', 1, 0.0001, 0.0002, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, '2026-01-14 09:09:58', '0001-01-01 00:00:00', NULL);
INSERT INTO `parameter` VALUES (2, 'test', 'bbb', 1, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, '2026-01-15 01:01:36', '0001-01-01 00:00:00', b'0');
INSERT INTO `parameter` VALUES (3, 'test11', 'bbb22', 0, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, '2026-01-15 01:01:49', '2026-01-15 16:12:06', b'0');
INSERT INTO `parameter` VALUES (4, '奥迪A4', '001', 1, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, '2026-01-15 16:26:13', '0001-01-01 00:00:00', b'0');

-- ----------------------------
-- Table structure for printrecord
-- ----------------------------
DROP TABLE IF EXISTS `printrecord`;
CREATE TABLE `printrecord`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT COMMENT '主键ID',
  `Name` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '名称',
  `ParameterId` bigint(20) NOT NULL COMMENT '参数id',
  `RoofCode` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '顶棚代号',
  `FactoryCode` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '工厂代号',
  `ProductCode` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '产品代号',
  `CertNo` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '行驶认证号',
  `ResultCode` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '生成二维码',
  `CreateTime` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
  `UpdateTime` datetime NOT NULL COMMENT '更新时间',
  `IsDeleted` tinyint(4) NOT NULL DEFAULT 0 COMMENT '是否删除（false=0，true=1）',
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 5 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '打印记录表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of printrecord
-- ----------------------------
INSERT INTO `printrecord` VALUES (1, '18C 867 501A', 1, '686', '4ES', 'D', 'FH18GV02', '6864ESDD10E002N', '2026-01-14 23:09:24', '0001-01-01 00:00:00', 0);
INSERT INTO `printrecord` VALUES (2, '18C 867 501A', 1, '686', '4ES', 'D', 'FH18GV02', '6864ESDD10E003O', '2026-01-14 23:09:39', '0001-01-01 00:00:00', 0);
INSERT INTO `printrecord` VALUES (3, '18C 867 501A', 1, '686', '4ES', 'D', 'FH18GV02', '6864ESDD10E004P', '2026-01-14 23:09:47', '0001-01-01 00:00:00', 0);
INSERT INTO `printrecord` VALUES (4, '18C 867 501A', 1, '686', '4ES', 'D', 'FH18GV02', '6864ESDD10E005Q', '2026-01-14 23:09:49', '0001-01-01 00:00:00', 0);

-- ----------------------------
-- Table structure for testrecord
-- ----------------------------
DROP TABLE IF EXISTS `testrecord`;
CREATE TABLE `testrecord`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT COMMENT '主键ID',
  `HarnessName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '线束名称',
  `ParameterId` bigint(20) NULL DEFAULT NULL COMMENT '参数id',
  `BarCodeId` bigint(20) NULL DEFAULT NULL COMMENT '二维码id',
  `BarCodeName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '二维码名称',
  `DrvVanityCurr` decimal(10, 4) NULL DEFAULT NULL COMMENT '主驾化妆灯电流值(uA)',
  `DrvSensorRes` decimal(10, 4) NULL DEFAULT NULL COMMENT '主驾传感器电阻值(kΩ)',
  `DrvReadingCurr` decimal(10, 4) NULL DEFAULT NULL COMMENT '主驾阅读灯电流值(mA)',
  `PassVanityCurr` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾化妆灯电流值(uA)',
  `PassSensorRes` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾传感器电阻值(kΩ)',
  `PassReadingCurr` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾阅读灯电流值(mA)',
  `PassUsbRes` decimal(10, 4) NULL DEFAULT NULL COMMENT '副驾USB模块电阻值(kΩ)',
  `MainReadingCurr` decimal(10, 4) NOT NULL DEFAULT 0 COMMENT '主阅读灯电流值(mA)',
  `UsbCurr` decimal(10, 4) NOT NULL DEFAULT 0 COMMENT 'USB模块电流值(mA)',
  `IsCurrentOK` tinyint(4) NOT NULL DEFAULT 0 COMMENT '电流检测结果（0:失败, 1:成功）',
  `IsVision1OK` tinyint(4) NOT NULL DEFAULT 0 COMMENT '视觉1检测结果（0:失败, 1:成功）',
  `IsVision2OK` tinyint(4) NOT NULL DEFAULT 0 COMMENT '视觉2检测结果（0:失败, 1:成功）',
  `Vision1Path` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '视觉1检测图片',
  `Vision2Path` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '视觉2检测图片',
  `IsResultOK` tinyint(4) NOT NULL COMMENT '最终检测结果',
  `Rule` varchar(800) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '规则',
  `CameraProgram` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '相机程序',
  `CreateTime` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
  `UpdateTime` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP COMMENT '更新时间',
  `IsDeleted` tinyint(4) NOT NULL DEFAULT 0 COMMENT '是否删除（0:未删除, 1:已删除）',
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `idx_HarnessName`(`HarnessName`) USING BTREE,
  INDEX `idx_BarCodeId`(`BarCodeId`) USING BTREE,
  INDEX `idx_ParameterId`(`ParameterId`) USING BTREE,
  INDEX `idx_IsDeleted_CreateTime`(`IsDeleted`, `CreateTime`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 4 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '线束检测记录表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of testrecord
-- ----------------------------
INSERT INTO `testrecord` VALUES (1, '1', 1, 1, '18C 867 501A', 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0, 0, 0, NULL, '', 1, '{\"HarnessName\":\"1\",\"Spec\":\"2\",\"CameraStatus\":true,\"DrvVanityCurrUp\":0.0001,\"DrvVanityCurrLow\":0.0002,\"DrvSensorResUp\":0.0000,\"DrvSensorResLow\":0.0000,\"DrvReadingCurrUp\":0.0000,\"DrvReadingCurrLow\":0.0000,\"PassVanityCurrUp\":0.0000,\"PassVanityCurrLow\":0.0000,\"PassSensorResUp\":0.0000,\"PassSensorResLow\":0.0000,\"PassReadingCurrUp\":0.0000,\"PassReadingCurrLow\":0.0000,\"PassUsbResUp\":0.0000,\"PassUsbResLow\":0.0000,\"Id\":1,\"CreateTime\":\"2026-01-14T09:09:58\",\"UpdateTime\":\"0001-01-01T00:00:00\",\"IsDeleted\":false}', NULL, '2026-01-15 00:21:47', '0001-01-01 00:00:00', 0);
INSERT INTO `testrecord` VALUES (2, '1', 1, 1, '18C 867 501A', 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0, 0, 0, '', '', 1, '{\"HarnessName\":\"1\",\"Spec\":\"2\",\"CameraStatus\":true,\"DrvVanityCurrUp\":0.0001,\"DrvVanityCurrLow\":0.0002,\"DrvSensorResUp\":0.0000,\"DrvSensorResLow\":0.0000,\"DrvReadingCurrUp\":0.0000,\"DrvReadingCurrLow\":0.0000,\"PassVanityCurrUp\":0.0000,\"PassVanityCurrLow\":0.0000,\"PassSensorResUp\":0.0000,\"PassSensorResLow\":0.0000,\"PassReadingCurrUp\":0.0000,\"PassReadingCurrLow\":0.0000,\"PassUsbResUp\":0.0000,\"PassUsbResLow\":0.0000,\"Id\":1,\"CreateTime\":\"2026-01-14T09:09:58\",\"UpdateTime\":\"0001-01-01T00:00:00\",\"IsDeleted\":false}', NULL, '2026-01-15 00:23:12', '0001-01-01 00:00:00', 0);
INSERT INTO `testrecord` VALUES (3, '1', 1, 2, 'b1', 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0.0000, 0, 0, 0, '', NULL, 1, '{\"HarnessName\":\"1\",\"Spec\":\"2\",\"CameraStatus\":true,\"DrvVanityCurrUp\":0.0001,\"DrvVanityCurrLow\":0.0002,\"DrvSensorResUp\":0.0000,\"DrvSensorResLow\":0.0000,\"DrvReadingCurrUp\":0.0000,\"DrvReadingCurrLow\":0.0000,\"PassVanityCurrUp\":0.0000,\"PassVanityCurrLow\":0.0000,\"PassSensorResUp\":0.0000,\"PassSensorResLow\":0.0000,\"PassReadingCurrUp\":0.0000,\"PassReadingCurrLow\":0.0000,\"PassUsbResUp\":0.0000,\"PassUsbResLow\":0.0000,\"Id\":1,\"CreateTime\":\"2026-01-14T09:09:58\",\"UpdateTime\":\"0001-01-01T00:00:00\",\"IsDeleted\":false}', NULL, '2026-01-15 01:23:33', '0001-01-01 00:00:00', 0);

SET FOREIGN_KEY_CHECKS = 1;
