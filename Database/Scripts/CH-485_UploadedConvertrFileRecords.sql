CREATE TABLE uploaded_convertr_file_records(
id bigint NOT NULL AUTO_INCREMENT,
uploaded_convertr_file_id bigint NULL,
campaign_id int NULL,
form_id int NULL,
email varchar(1000) NULL,
json_result MEDIUMTEXT NULL,
record_status int NULL,
remarks TEXT NULL,
uploaded_by_email varchar(1000) NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_uploaded_convertr_file_records_id
ON uploaded_convertr_file_records(id);

CREATE INDEX idx_uploaded_convertr_file_records_uploadedconvertrfileid
ON uploaded_convertr_file_records(uploaded_convertr_file_id);

CREATE INDEX idx_uploaded_convertr_file_records_campaignid
ON uploaded_convertr_file_records(campaign_id);

CREATE INDEX idx_uploaded_convertr_file_records_formid
ON uploaded_convertr_file_records(form_id);

CREATE INDEX idx_uploaded_convertr_file_records_email
ON uploaded_convertr_file_records(email);

CREATE INDEX idx_uploaded_convertr_file_records_recordstatus
ON uploaded_convertr_file_records(record_status);

CREATE INDEX idx_uploaded_convertr_file_records_uploadedbyemail
ON uploaded_convertr_file_records(uploaded_by_email);

CREATE INDEX idx_uploaded_convertr_file_records_isdeleted
ON uploaded_convertr_file_records(is_deleted);