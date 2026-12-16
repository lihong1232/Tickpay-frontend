USE tick_pay;

CREATE TABLE `error_log` (
   `id` bigint NOT NULL AUTO_INCREMENT,
   `create_at` datetime NOT NULL,
   `level` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
   `message` text COLLATE utf8mb4_unicode_ci,
   `exception` mediumtext COLLATE utf8mb4_unicode_ci,
   `tracing_id` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
   `url` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
   `method` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
   PRIMARY KEY (`id`),
   KEY `idx_error_log_create_at` (`create_at`),
   KEY `idx_error_log_tracing_id` (`tracing_id`)
 ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 按时间清理 system_log 需要 create_at 索引（如已存在可忽略报错）
ALTER TABLE `system_log` ADD KEY `idx_system_log_create_at` (`create_at`);
