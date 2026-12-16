SELECT
    OBJECT_NAME(object_id) AS TabloAdi,
    name AS IndeksAdi
FROM sys.indexes
WHERE index_id > 0
AND is_primary_key = 0
AND OBJECTPROPERTY(object_id, 'IsUserTable') = 1
ORDER BY TabloAdi;