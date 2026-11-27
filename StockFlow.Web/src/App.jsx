import { useEffect, useState } from 'react';

const API_BASE = 'http://localhost:5084/api';

export default function App() {
  const [products, setProducts] = useState([]);
  const [lowStock, setLowStock] = useState([]);
  const [orders, setOrders] = useState([]);
  const [metrics, setMetrics] = useState(null);
  const [notification, setNotification] = useState(null);

  // Form states
  const [newProduct, setNewProduct] = useState({
    sku: '',
    name: '',
    price: '',
    initialStock: '',
    minStockLevel: 3,
  });

  const [orderForm, setOrderForm] = useState({
    productId: '',
    customerType: 'Regular',
    quantity: 1,
  });

  const showToast = (type, message) => {
    setNotification({ type, message });
    setTimeout(() => setNotification(null), 4000);
  };

  const fetchAllData = async () => {
    try {
      const [prodRes, lowRes, ordRes, metRes] = await Promise.all([
        fetch(`${API_BASE}/Products`),
        fetch(`${API_BASE}/Products/low-stock`),
        fetch(`${API_BASE}/Orders`),
        fetch(`${API_BASE}/Orders/metrics`),
      ]);

      const prodData = await prodRes.json();
      setProducts(prodData);
      setLowStock(await lowRes.json());
      setOrders(await ordRes.json());
      setMetrics(await metRes.json());

      if (prodData.length > 0 && !orderForm.productId) {
        setOrderForm((prev) => ({ ...prev, productId: prodData[0].id }));
      }
    } catch {
      showToast('error', 'Gagal terhubung ke API .NET (Pastikan dotnet run berjalan di port 5084)');
    }
  };

  useEffect(() => {
    fetchAllData();
  }, []);

  // Handler Tambah Produk
  const handleCreateProduct = async (e) => {
    e.preventDefault();
    const res = await fetch(`${API_BASE}/Products`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        sku: newProduct.sku,
        name: newProduct.name,
        price: Number(newProduct.price),
        initialStock: Number(newProduct.initialStock),
        minStockLevel: Number(newProduct.minStockLevel),
      }),
    });

    const data = await res.json();
    if (!res.ok) {
      showToast('error', data.message || 'Gagal menambah produk');
      return;
    }

    showToast('success', `Produk ${data.name} berhasil ditambahkan!`);
    setNewProduct({ sku: '', name: '', price: '', initialStock: '', minStockLevel: 3 });
    fetchAllData();
  };

  // Handler Buat Pesanan (Potong Stok + Factory Diskon)
  const handleCreateOrder = async (e) => {
    e.preventDefault();
    const res = await fetch(`${API_BASE}/Orders`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        productId: Number(orderForm.productId),
        customerType: orderForm.customerType,
        quantity: Number(orderForm.quantity),
      }),
    });

    const data = await res.json();
    if (!res.ok) {
      showToast('error', data.message || 'Transaksi ditolak');
      return;
    }

    showToast(
      'success',
      `Order #${data.id} sukses! Total: Rp ${Number(data.totalPrice).toLocaleString('id-ID')}`
    );
    fetchAllData();
  };

  // Handler Restock Cepat (+10 unit)
  const handleQuickRestock = async (productId) => {
    const res = await fetch(`${API_BASE}/Products/${productId}/restock`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ quantity: 10, notes: 'Quick restock via Dashboard SPA' }),
    });

    if (res.ok) {
      showToast('success', 'Stok berhasil ditambah +10 unit');
      fetchAllData();
    }
  };

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100 p-6 font-sans">
      <div className="max-w-6xl mx-auto space-y-6">
        {/* Header */}
        <header className="flex flex-col sm:flex-row sm:items-center sm:justify-between border-b border-slate-800 pb-4 gap-3">
          <div>
            <h1 className="text-2xl font-bold text-emerald-400">StockFlow Inventory & POS</h1>
            <p className="text-sm text-slate-400">
              React SPA + ASP.NET Core Web API (.NET 11) + SQL Server
            </p>
          </div>
          {metrics && (
            <div className="bg-slate-900 border border-slate-800 px-4 py-2 rounded-lg text-xs">
              <span className="text-slate-400">Session Orders Processed (Singleton): </span>
              <span className="font-bold text-amber-400 text-sm">
                {metrics.totalOrdersProcessedInSession}
              </span>
            </div>
          )}
        </header>

        {/* Notifikasi Toast */}
        {notification && (
          <div
            className={`p-3 rounded-lg text-sm font-medium border ${
              notification.type === 'success'
                ? 'bg-emerald-950/80 border-emerald-500 text-emerald-300'
                : 'bg-rose-950/80 border-rose-500 text-rose-300'
            }`}
          >
            {notification.message}
          </div>
        )}

        {/* Low Stock Alert Banner (ADO.NET Raw SQL Endpoint) */}
        {lowStock.length > 0 && (
          <div className="bg-amber-950/40 border border-amber-500/50 rounded-xl p-4">
            <h2 className="text-sm font-semibold text-amber-400 mb-2">
              Low-Stock Alert (ADO.NET Raw SQL Query) — {lowStock.length} Produk Menipis
            </h2>
            <div className="flex flex-wrap gap-2">
              {lowStock.map((item) => (
                <span
                  key={item.id}
                  className="text-xs bg-amber-900/50 border border-amber-700 px-3 py-1 rounded-full text-amber-200"
                >
                  {item.sku} - {item.name} (Sisa: <b>{item.stock}</b> / Min: {item.minStockLevel})
                </span>
              ))}
            </div>
          </div>
        )}

        {/* Grid Form: Simulasi Order & Tambah Produk */}
        <div className="grid md:grid-cols-2 gap-6">
          {/* Form Transaksi Order */}
          <form
            onSubmit={handleCreateOrder}
            className="bg-slate-900 border border-slate-800 p-5 rounded-xl space-y-4"
          >
            <h2 className="text-lg font-semibold text-white">Simulasi Buat Pesanan (Order)</h2>
            <div>
              <label className="block text-xs text-slate-400 mb-1">Pilih Produk</label>
              <select
                value={orderForm.productId}
                onChange={(e) => setOrderForm({ ...orderForm, productId: e.target.value })}
                className="w-full bg-slate-800 border border-slate-700 rounded-lg px-3 py-2 text-sm"
                required
              >
                {products.map((p) => (
                  <option key={p.id} value={p.id}>
                    {p.sku} - {p.name} (Rp {p.price.toLocaleString('id-ID')} | Stok: {p.stock})
                  </option>
                ))}
              </select>
            </div>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs text-slate-400 mb-1">
                  Tipe Pelanggan (Factory Discount)
                </label>
                <select
                  value={orderForm.customerType}
                  onChange={(e) => setOrderForm({ ...orderForm, customerType: e.target.value })}
                  className="w-full bg-slate-800 border border-slate-700 rounded-lg px-3 py-2 text-sm"
                >
                  <option value="Regular">Regular (0%)</option>
                  <option value="VIP">VIP (Diskon 10%)</option>
                  <option value="Wholesale">Wholesale (Diskon 20%)</option>
                </select>
              </div>
              <div>
                <label className="block text-xs text-slate-400 mb-1">Jumlah Beli</label>
                <input
                  type="number"
                  min="1"
                  value={orderForm.quantity}
                  onChange={(e) => setOrderForm({ ...orderForm, quantity: e.target.value })}
                  className="w-full bg-slate-800 border border-slate-700 rounded-lg px-3 py-2 text-sm"
                  required
                />
              </div>
            </div>
            <button
              type="submit"
              className="w-full bg-emerald-600 hover:bg-emerald-500 text-white font-medium py-2 rounded-lg text-sm transition cursor-pointer"
            >
              Proses Order & Potong Stok
            </button>
          </form>

          {/* Form Tambah Produk Baru */}
          <form
            onSubmit={handleCreateProduct}
            className="bg-slate-900 border border-slate-800 p-5 rounded-xl space-y-4"
          >
            <h2 className="text-lg font-semibold text-white">Tambah Produk Katalog</h2>
            <div className="grid grid-cols-2 gap-3">
              <input
                type="text"
                placeholder="SKU (cth: SKU-002)"
                value={newProduct.sku}
                onChange={(e) => setNewProduct({ ...newProduct, sku: e.target.value })}
                className="bg-slate-800 border border-slate-700 rounded-lg px-3 py-2 text-sm"
                required
              />
              <input
                type="text"
                placeholder="Nama Barang"
                value={newProduct.name}
                onChange={(e) => setNewProduct({ ...newProduct, name: e.target.value })}
                className="bg-slate-800 border border-slate-700 rounded-lg px-3 py-2 text-sm"
                required
              />
            </div>
            <div className="grid grid-cols-3 gap-3">
              <input
                type="number"
                placeholder="Harga"
                value={newProduct.price}
                onChange={(e) => setNewProduct({ ...newProduct, price: e.target.value })}
                className="bg-slate-800 border border-slate-700 rounded-lg px-3 py-2 text-sm"
                required
              />
              <input
                type="number"
                placeholder="Stok Awal"
                value={newProduct.initialStock}
                onChange={(e) => setNewProduct({ ...newProduct, initialStock: e.target.value })}
                className="bg-slate-800 border border-slate-700 rounded-lg px-3 py-2 text-sm"
                required
              />
              <input
                type="number"
                placeholder="Min Stok"
                value={newProduct.minStockLevel}
                onChange={(e) => setNewProduct({ ...newProduct, minStockLevel: e.target.value })}
                className="bg-slate-800 border border-slate-700 rounded-lg px-3 py-2 text-sm"
                required
              />
            </div>
            <button
              type="submit"
              className="w-full bg-sky-600 hover:bg-sky-500 text-white font-medium py-2 rounded-lg text-sm transition cursor-pointer"
            >
              Simpan Produk Baru
            </button>
          </form>
        </div>

        {/* Tabel Daftar Produk */}
        <div className="bg-slate-900 border border-slate-800 rounded-xl overflow-hidden">
          <div className="px-5 py-3 border-b border-slate-800 flex justify-between items-center">
            <h2 className="font-semibold">Katalog Inventaris Gudang</h2>
            <span className="text-xs text-slate-400">{products.length} item terdaftar</span>
          </div>
          <div className="overflow-x-auto">
            <table className="w-full text-sm text-left">
              <thead className="bg-slate-800/60 text-slate-400 text-xs uppercase">
                <tr>
                  <th className="px-4 py-3">SKU</th>
                  <th className="px-4 py-3">Nama Produk</th>
                  <th className="px-4 py-3">Harga</th>
                  <th className="px-4 py-3">Stok</th>
                  <th className="px-4 py-3">Min Stok</th>
                  <th className="px-4 py-3 text-right">Aksi</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-800">
                {products.map((p) => (
                  <tr key={p.id} className="hover:bg-slate-800/30">
                    <td className="px-4 py-3 font-mono text-xs text-sky-400">{p.sku}</td>
                    <td className="px-4 py-3 font-medium">{p.name}</td>
                    <td className="px-4 py-3">Rp {p.price.toLocaleString('id-ID')}</td>
                    <td className="px-4 py-3">
                      <span
                        className={`px-2 py-0.5 rounded text-xs font-semibold ${
                          p.stock <= p.minStockLevel
                            ? 'bg-rose-500/20 text-rose-400'
                            : 'bg-emerald-500/20 text-emerald-400'
                        }`}
                      >
                        {p.stock}
                      </span>
                    </td>
                    <td className="px-4 py-3 text-slate-400">{p.minStockLevel}</td>
                    <td className="px-4 py-3 text-right">
                      <button
                        onClick={() => handleQuickRestock(p.id)}
                        className="bg-slate-800 hover:bg-slate-700 border border-slate-700 px-3 py-1 rounded text-xs transition cursor-pointer"
                      >
                        + Restock (10)
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        {/* Tabel Riwayat Transaksi Terakhir */}
        <div className="bg-slate-900 border border-slate-800 rounded-xl overflow-hidden">
          <div className="px-5 py-3 border-b border-slate-800">
            <h2 className="font-semibold">Riwayat Transaksi Pesanan</h2>
          </div>
          <div className="overflow-x-auto">
            <table className="w-full text-sm text-left">
              <thead className="bg-slate-800/60 text-slate-400 text-xs uppercase">
                <tr>
                  <th className="px-4 py-3">Order ID</th>
                  <th className="px-4 py-3">Produk</th>
                  <th className="px-4 py-3">Kategori</th>
                  <th className="px-4 py-3">Qty</th>
                  <th className="px-4 py-3">Total (Setelah Diskon)</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-800">
                {orders.map((o) => (
                  <tr key={o.id}>
                    <td className="px-4 py-3 font-mono text-xs">#{o.id}</td>
                    <td className="px-4 py-3">{o.product?.name ?? `Product #${o.productId}`}</td>
                    <td className="px-4 py-3">
                      <span className="bg-indigo-500/20 text-indigo-300 px-2 py-0.5 rounded text-xs">
                        {o.customerType}
                      </span>
                    </td>
                    <td className="px-4 py-3">{o.quantity}</td>
                    <td className="px-4 py-3 font-medium text-emerald-400">
                      Rp {Number(o.totalPrice).toLocaleString('id-ID')}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
  );
}