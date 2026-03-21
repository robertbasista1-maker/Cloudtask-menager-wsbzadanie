FROM postgres:15-alpine

# Opcjonalnie: jeśli masz plik .sql z tabelami, 
# odkomentuj linię poniżej, aby baza stworzyła się automatycznie:
# COPY init.sql /docker-entrypoint-initdb.d/

ENV POSTGRES_DB=cloud_db
ENV POSTGRES_USER=user
ENV POSTGRES_PASSWORD=password