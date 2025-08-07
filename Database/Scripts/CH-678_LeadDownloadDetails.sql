CREATE TABLE lead_download_details(
id bigint NOT NULL AUTO_INCREMENT,
email varchar(1000) NULL,
site_id int NULL,
site_name varchar(1000) NULL,
campaign_id int NULL,
form_id int NULL,
date_downloaded datetime NULL,
asset_downloaded varchar(1000) NULL,
`url` mediumtext NULL,
ip_address varchar(1000) NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_lead_download_details_id
ON lead_download_details(id);

CREATE INDEX idx_lead_download_details_siteid
ON lead_download_details(site_id);

CREATE INDEX idx_lead_download_details_sitename
ON lead_download_details(site_name);

CREATE INDEX idx_lead_download_details_campaignid
ON lead_download_details(campaign_id);

CREATE INDEX idx_ulead_download_details_formid
ON lead_download_details(form_id);

CREATE INDEX idx_lead_download_details_email
ON lead_download_details(email);

CREATE INDEX idx_lead_download_details_isdeleted
ON lead_download_details(is_deleted);

CREATE INDEX idx_lead_download_details_ipaddress
ON lead_download_details(ip_address);