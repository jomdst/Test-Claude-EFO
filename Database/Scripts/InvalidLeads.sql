CREATE TABLE invalid_leads_batch_job_logs(
id bigint NOT NULL AUTO_INCREMENT,
started_at datetime NULL,
completed_at datetime NULL,
created_ts_start datetime NULL,
created_ts_end datetime NULL,
lead_count int NULL,
job_status varchar(50) NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_invalid_leads_batch_job_logs_id
ON invalid_leads_batch_job_logs(id);

CREATE INDEX idx_invalid_leads_batch_job_logs_isdeleted
ON invalid_leads_batch_job_logs(is_deleted);

CREATE TABLE invalid_leads(
id bigint NOT NULL AUTO_INCREMENT,
lead_id bigint NULL,
lead_created_at datetime NULL,
publisher varchar(1000) NULL,
publisher_id int NULL,
first_name varchar(1000) NULL,
last_name varchar(1000) NULL,
email varchar(1000) NULL,
post_code varchar(50) NULL,
advertiser varchar(1000) NULL,
advertiser_id int NULL,
campaign_id int NULL,
campaign_name varchar(1000) NULL,
qa_flags text NULL,
invalid_reasons text NULL,
invalid_leads_batch_job_log_id bigint NULL,
version int NULL,
current_version int NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_invalid_leads_id
ON invalid_leads(id);

CREATE INDEX idx_invalid_leads_lead_id
ON invalid_leads(lead_id);

CREATE INDEX idx_invalid_leads_isdeleted
ON invalid_leads(is_deleted);

CREATE TABLE invalid_processor_job_leads(
id bigint NOT NULL AUTO_INCREMENT,
processor_job_lead_id bigint NULL,
created_ts datetime NULL,
lead_id bigint NULL,
campaign_id bigint NULL,
message text NULL,
processor_job_id int NULL,
campaign_job_label text NULL,
invalid_leads_batch_job_log_id bigint NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_invalid_processor_job_leads_id
ON invalid_processor_job_leads(id);

CREATE INDEX idx_invalid_processor_job_leads_lead_id
ON invalid_processor_job_leads(lead_id);

CREATE INDEX idx_invalid_processor_job_leads_campaign_id
ON invalid_processor_job_leads(campaign_id);

CREATE INDEX idx_invalid_processor_job_leads_isdeleted
ON invalid_processor_job_leads(is_deleted);