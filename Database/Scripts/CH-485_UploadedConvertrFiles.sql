CREATE TABLE uploaded_convertr_files(
id bigint NOT NULL AUTO_INCREMENT,
`filename` varchar(5000) NULL,
`label` TEXT NULL,
tag int NULL,
campaign_id int NULL,
form_id int NULL,
email varchar(1000) NULL,
uploaded_status int NULL,
total_leads_count int NULL,
Successful_leads_count int NULL,
Successful_leads_filename TEXT NULL,
failed_leads_count int NULL,
failed_leads_filename TEXT NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_uploaded_convertr_files_id
ON uploaded_convertr_files(id);

CREATE INDEX idx_uploaded_convertr_files_campaignid
ON uploaded_convertr_files(campaign_id);

CREATE INDEX idx_uploaded_convertr_files_formid
ON uploaded_convertr_files(form_id);

CREATE INDEX idx_uploaded_convertr_files_tag
ON uploaded_convertr_files(tag);

CREATE INDEX idx_uploaded_convertr_files_uploadedstatus
ON uploaded_convertr_files(uploaded_status);

CREATE INDEX idx_uploaded_convertr_files_email
ON uploaded_convertr_files(email);

CREATE INDEX idx_uploaded_convertr_files_isdeleted
ON uploaded_convertr_files(is_deleted);