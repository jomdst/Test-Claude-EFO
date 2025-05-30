CREATE TABLE leads_list_crawler(
id bigint NOT NULL AUTO_INCREMENT,
last_id bigint NULL,
`take` int NULL,
`skip` int NULL,
page_result int NULL,
json_result MEDIUMTEXT NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_leads_list_crawler_id
ON leads_list_crawler(id);

CREATE INDEX idx_leads_list_crawler_take
ON leads_list_crawler(take);

CREATE INDEX idx_leads_list_crawler_skip
ON leads_list_crawler(skip);

CREATE INDEX idx_leads_list_crawler_lastid
ON leads_list_crawler(last_id);

CREATE INDEX idx_leads_list_crawler_pageresult
ON leads_list_crawler(page_result);

CREATE INDEX idx_leads_list_crawler_isdeleted
ON leads_list_crawler(is_deleted);