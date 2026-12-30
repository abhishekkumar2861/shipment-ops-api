import { Layout } from './components/Layout';
import { ShipmentsTable } from './components/ShipmentsTable';

export default function App() {
    return (
        <Layout>
            <h1 className="page-title">Shipments</h1>
            <ShipmentsTable />
        </Layout>
    );
}