CREATE TABLE convertr_publisher_fields(
id bigint NOT NULL AUTO_INCREMENT,
campaign_id int NULL,
form_id int NULL,
form_name varchar(5000) NULL,
form_fields MEDIUMTEXT NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_convertr_publisher_fields_id
ON convertr_publisher_fields(id);

CREATE INDEX idx_convertr_publisher_fields_campaignid
ON convertr_publisher_fields(campaign_id);

CREATE INDEX idx_convertr_publisher_fields_formid
ON convertr_publisher_fields(form_id);

CREATE INDEX idx_convertr_publisher_fields_formname
ON convertr_publisher_fields(form_name);

CREATE INDEX idx_leads_list_crawler_isdeleted
ON convertr_publisher_fields(is_deleted);