CREATE TABLE adestra_leads_list_items(
id bigint NOT NULL AUTO_INCREMENT,
leads_list_header_id bigint NULL,
list_id int NULL,
contact_id int NULL,
email varchar(1000) NULL,
first_name varchar(1000) NULL,
last_name varchar(1000) NULL,
workspace_id int NULL,
campaign_id int NULL,
launch_id int NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_adestra_leads_list_items_id
ON adestra_leads_list_items(id);

CREATE INDEX idx_adestra_leads_list_items_leadslistheaderid
ON adestra_leads_list_items(leads_list_header_id);

CREATE INDEX idx_adestra_leads_list_items_listid
ON adestra_leads_list_items(list_id);

CREATE INDEX idx_adestra_leads_list_items_contactid
ON adestra_leads_list_items(contact_id);

CREATE INDEX idx_adestra_leads_list_items_email
ON adestra_leads_list_items(email);

CREATE INDEX idx_adestra_leads_list_items_workspaceid
ON adestra_leads_list_items(workspace_id);

CREATE INDEX idx_adestra_leads_list_items_campaignid
ON adestra_leads_list_items(campaign_id);

CREATE INDEX idx_adestra_leads_list_items_launchid
ON adestra_leads_list_items(launch_id);

CREATE INDEX idx_adestra_leads_list_items_isdeleted
ON adestra_leads_list_items(is_deleted);