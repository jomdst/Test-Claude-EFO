CREATE TABLE adestra_lists(
id bigint NOT NULL AUTO_INCREMENT,
`page` int NULL,
`take` int NULL,
`skip` int NULL,
page_result int NULL,
last_id int NULL,
json_result MEDIUMTEXT NULL,
is_deleted bit(1) NULL,
created_on datetime NULL,
created_by bigint NULL,
updated_on datetime NULL,
updated_by bigint NULL,
PRIMARY KEY (id)
);

CREATE INDEX idx_adestra_lists_id
ON adestra_lists(id);

CREATE INDEX idx_adestra_lists_page
ON adestra_lists(page);

CREATE INDEX idx_adestra_lists_take
ON adestra_lists(take);

CREATE INDEX idx_adestra_lists_skip
ON adestra_lists(skip);

CREATE INDEX idx_adestra_lists_lastid
ON adestra_lists(last_id);

CREATE INDEX idx_adestra_lists_pageresult
ON adestra_lists(page_result);

CREATE INDEX idx_adestra_lists_isdeleted
ON adestra_lists(is_deleted);
