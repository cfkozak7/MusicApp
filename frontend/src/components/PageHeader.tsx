interface PageHeaderProps {
    title: string;
    kicker?: string;
}

export default function PageHeader({ title, kicker }: PageHeaderProps) {
    return (
        <header className="page-header">
            {kicker && <p className="page-header-kicker">{kicker}</p>}
            <h1>{title}</h1>
        </header>
    );
}
