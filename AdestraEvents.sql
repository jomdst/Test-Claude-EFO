CREATE TABLE adestra_events(
id bigint NOT NULL,
lead_list_item_id bigint NOT NULL,
contact_id int NULL,
workspace_id int NULL,
campaign_id int NULL,
launch_id int NULL,
link_url varchar(5000) NULL,
event_type varchar(50) NULL,
time_stamp datetime NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_adestra_events_id
ON adestra_events(id);

CREATE INDEX idx_adestra_events_contactid
ON adestra_events(contact_id);

CREATE INDEX idx_adestra_events_workspaceid
ON adestra_events(workspace_id);

CREATE INDEX idx_adestra_events_launchid
ON adestra_events(launch_id);

CREATE INDEX idx_adestra_events_isdeleted
ON adestra_events(is_deleted);