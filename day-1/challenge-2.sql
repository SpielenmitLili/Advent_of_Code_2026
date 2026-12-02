-- Using the database from the first challange today
-- Find the least common IDs in the database
SELECT TOP 3 ID, count(*) as count_id
FROM day_1
GROUP BY ID
ORDER BY count_id asc

-- Get the result
SELECT (212 * 588 * 525) 
