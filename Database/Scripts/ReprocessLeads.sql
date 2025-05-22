CREATE TABLE reprocess_leads(
id bigint NOT NULL AUTO_INCREMENT,
leads_list_header_id bigint NULL,
campaign_id int NULL,
workspace_id int NULL,
table_id int NULL,
list_id int NULL,
list_name varchar(1000) NULL,
list_count int NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_reprocess_leads_id
ON reprocess_leads(id);

CREATE INDEX idx_reprocess_leadslistheaderid
ON reprocess_leads(leads_list_header_id);

CREATE INDEX idx_reprocess_leads_campaignid
ON reprocess_leads(campaign_id);

CREATE INDEX idx_reprocess_leads_workspaceid
ON reprocess_leads(workspace_id);

CREATE INDEX idx_reprocess_leads_tableid
ON reprocess_leads(table_id);

CREATE INDEX idx_reprocess_leads_listid
ON reprocess_leads(list_id);

CREATE INDEX idx_reprocess_leads_listcount
ON reprocess_leads(list_count);

CREATE INDEX idx_reprocess_leads_isdeleted
ON reprocess_leads(is_deleted);