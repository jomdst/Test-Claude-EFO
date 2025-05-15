CREATE TABLE adestra_leads_list_header(
id bigint NOT NULL AUTO_INCREMENT,
table_id int NULL,
list_id int NULL,
list_name varchar(1000) NULL,
list_description varchar(2000) NULL,
list_count int NULL,
list_type varchar(1000) NULL,
expiry_period varchar(5000) NULL,
workspace_id int NULL,
campaign_id int NULL,
owner_user_id int NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_leads_list_header_id
ON adestra_leads_list_header(id);

CREATE INDEX idx_leads_list_header_tableid
ON adestra_leads_list_header(table_id);

CREATE INDEX idx_leads_list_header_listid
ON adestra_leads_list_header(list_id);

CREATE INDEX idx_leads_list_header_listname
ON adestra_leads_list_header(list_name);

CREATE INDEX idx_leads_list_header_listcount
ON adestra_leads_list_header(list_count);

CREATE INDEX idx_leads_list_header_workspaceid
ON adestra_leads_list_header(workspace_id);

CREATE INDEX idx_leads_list_header_campaignid
ON adestra_leads_list_header(campaign_id);

CREATE INDEX idx_leads_list_header_owneruserid
ON adestra_leads_list_header(owner_user_id);

CREATE INDEX idx_leads_list_header_isdeleted
ON adestra_leads_list_header(is_deleted);
