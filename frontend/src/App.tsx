import { Navigate, NavLink, Route, Routes } from "react-router";
import { FilamentsPage } from "./pages/FilamentsPage";
import { PrintersPage } from "./pages/PrintersPage";
import { PrintJobsPage } from "./pages/PrintJobsPage";
import { PrintJobDetailPage } from "./pages/PrintJobDetailPage";
import { FilamentDetailPage } from "./pages/FilamentDetailPage";
import { HealthStatus } from "./components/HealthStatus";

export default function App() {
    return (
        <>
            <header className="container">
                <nav>
                    <ul>
                        <li><strong>PrintTracker</strong></li>
                        <li><HealthStatus /></li>
                    </ul>
                    <ul>
                        <li><NavLink to="/filaments">Filaments</NavLink></li>
                        <li><NavLink to="/printers">Printers</NavLink></li>
                        <li><NavLink to="/jobs">Print Jobs</NavLink></li>
                    </ul>
                </nav>
            </header>
            <main className="container">
                <Routes>
                    <Route path="/" element={<Navigate to="/filaments" replace />} />
                    <Route path="/filaments" element={<FilamentsPage />} />
                    <Route path="/filaments/:id" element={<FilamentDetailPage />} />
                    <Route path="/printers" element={<PrintersPage />} />
                    <Route path="/jobs" element={<PrintJobsPage />} />
                    <Route path="/jobs/:id" element={<PrintJobDetailPage />} />
                </Routes>
            </main>
        </>
    )
}