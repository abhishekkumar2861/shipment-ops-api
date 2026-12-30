import type { ReactNode } from 'react';

export function Layout({ children }: { children: ReactNode }) {
    return (
        <div className="app">
            <header className="app-header">
                <div className="container header-inner">
                    <span className="brand">ShipmentOps</span>
                    <nav aria-label="Main">
                        <a href="/" className="nav-link active">Shipments</a>
                    </nav>
                </div>
            </header>

            <main className="container app-main">{children}</main>

            <footer className="app-footer">
                <div className="container">Demo project with made-up data.</div>
            </footer>
        </div>
    );
}