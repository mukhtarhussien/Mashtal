# Neon database setup

1. Set the Neon connection string in the environment as `ConnectionStrings__Neon`. Do not commit credentials to `appsettings.json`.
2. Run `Migrations/001_create_store_tables.sql` once in the Neon SQL Editor.
3. Add product rows to `product`. Use `category` values `plant`, `honey`, `vinegar`, or `oil`; `image_url` should reference a file under `wwwroot` or a trusted image URL.
4. Checkout creates a row in `buy_request` and its line items in `buy_request_item`. The order total and item prices are recalculated from `product` on the server.

The application does not automatically apply schema changes. This script only creates the initial store tables and does not delete existing data.

5. Optionally set `WhatsApp__BusinessPhone` to the shop's full international number (digits only). A WhatsApp handoff link is then shown after saving an order; the order remains pending until staff reviews it.
