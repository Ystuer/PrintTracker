import { useQuery } from '@tanstack/react-query';
import { Link, useParams } from 'react-router';
import { api } from '../api/client';
import { euro } from '../utils/format';

export function FilamentDetailPage() {
    const id = Number(useParams().id);

    const filament = useQuery({ queryKey: ['filaments', id], queryFn: () => api.getFilament(id) });
    const profile = useQuery({ queryKey: ['filaments', id, 'profile'], queryFn: () => api.getProfile(id) });

    if (filament.isPending) return <p aria-busy="true">Loading filament…</p>;
    if (filament.isError) return <p>Could not load filament: {filament.error.message}</p>;

    const f = filament.data;

    return (
        <section>
            <p><Link to="/filaments">Back to filaments</Link></p>
            <h2>{f.brand} {f.color} <small>{f.material}</small></h2>

            <article>
                <progress value={f.remainingWeightGrams} max={f.spoolWeightGrams} />
                <div className="grid">
                    <div><small>Remaining</small><br />{Math.round(f.remainingWeightGrams)} of {f.spoolWeightGrams} g</div>
                    <div><small>Length left</small><br />{profile.data ? `${profile.data.remainingMeters.toFixed(1)} m` : '…'}</div>
                    <div><small>Price</small><br />{euro.format(f.pricePerKg)} / kg</div>
                    <div><small>Diameter</small><br />{f.diameterMm} mm</div>
                </div>
                {f.isLow && <p><mark>Low stock: less than 100 g left.</mark></p>}
            </article>

            <h3>Material profile</h3>
            {profile.isPending ? (
                <p aria-busy="true">Loading profile…</p>
            ) : profile.isError ? (
                <p>Could not load the profile.</p>
            ) : (
                <>
                    <table>
                        <tbody>
                            <tr><th>Nozzle temperature</th><td>{profile.data.nozzleTemp.min}–{profile.data.nozzleTemp.max} °C</td></tr>
                            <tr><th>Bed temperature</th><td>{profile.data.bedTemp.min}–{profile.data.bedTemp.max} °C</td></tr>
                            <tr><th>Density</th><td>{profile.data.densityGramsPerCm3} g/cm³</td></tr>
                            <tr><th>Enclosure</th><td>{profile.data.needsEnclosure ? 'Needed' : 'Not needed'}</td></tr>
                        </tbody>
                    </table>
                    {profile.data.tips.length > 0 && (
                        <ul>
                            {profile.data.tips.map((tip) => <li key={tip}>{tip}</li>)}
                        </ul>
                    )}
                </>
            )}
        </section>
    );
}