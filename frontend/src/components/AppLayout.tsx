import { Outlet } from "react-router/internal/react-server-client";
import Sidebar from "./Sidebar";
import "./AppLayout.css";

export default function AppLayout() {
    return (
        <div className="app-layout">
            <Sidebar/>
            <main className="main-content">
                <Outlet />
            </main>
        </div>
    );
}
