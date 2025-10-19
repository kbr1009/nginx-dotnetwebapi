FROM nginx:latest
RUN rm -f /etc/nginx/conf.d/*
COPY ./nginx/demo.conf /etc/nginx/conf.d/default.conf
COPY ./nginx/pages/index.html /var/www/html/index.html