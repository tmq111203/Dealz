import pandas as pd
import pyodbc
from sqlalchemy import create_engine

# Thông tin kết nối SQL Server
server = '.'         # hoặc tên máy chủ SQL
database = 'DealzDatabase'    # tên database
username = 'your_user'       # tên người dùng SQL Server
password = 'your_password'   # mật khẩu

# Kết nối qua pyodbc
conn_str = (
    'DRIVER={ODBC Driver 17 for SQL Server};'
    f'SERVER={server};DATABASE={database};'
    'Trusted_Connection=yes;'
)

# Truy vấn lịch sử mua hàng
query = """
SELECT 
    o.UserID,
    od.ProductID,
    od.Quantity,
    o.OrderDate
FROM 
    [Orders] o
JOIN 
    OrderDetails od ON o.OrderID = od.OrderID
JOIN 
    Products p ON od.ProductID = p.ProductID
"""

# Đọc dữ liệu vào DataFrame
df = pd.read_sql(query, pyodbc.connect(conn_str))

# Tiền xử lý (giả định Quantity thể hiện độ yêu thích)
df = df.rename(columns={"Quantity": "Rating"})
df["Rating"] = df["Rating"].clip(upper=5)  # Cắt ngưỡng nếu >5
df["Rating"] = df["Rating"].astype(float)

# Lưu ra file CSV để huấn luyện model
df[['UserID', 'ProductID', 'Rating']].to_csv(
    "purchase_history.csv", index=False)

print("da luu tai 'purchase_history.csv'")
