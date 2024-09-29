pg_dump -h 192.168.0.75 -p 5432 -U postgres DeliveryService > dump.sql
psql -h localhost -p 5432 -U postgres -d DeliveryService < dump.sql