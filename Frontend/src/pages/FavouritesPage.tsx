import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import CarList from "../components/CarList";
import Loading from "../components/Loading";
import { queryKeys } from "../queries/queryKeys";
import { carService } from "../Services/carService";
import { useAuthStore } from "../store/useAuthStore";
import { useCarStore } from "../store/useCarStore";

function getCarId(car: string): string | undefined {
    return car.match(/^\(([^,]+)/)?.[1].trim();
}

export default function FavoritesPage() {
    const queryClient = useQueryClient();
    const user = useAuthStore((state) => state.user);
    const favoriteIdsByUser = useCarStore((state) => state.favoriteCarIdsByUser);
    const removeFavorite = useCarStore((state) => state.removeFavorite);
    const favoriteIds = user ? favoriteIdsByUser[user.id] ?? [] : [];

    const {
        data: cars = [],
        isPending,
        isError,
        error,
    } = useQuery({
        queryKey: queryKeys.cars,
        queryFn: ({ signal }) => carService.getAll(signal),
    });

    const deleteMutation = useMutation({
        mutationFn: (id: string) => carService.delete(id),
        onSuccess: async (_data, id) => {
            if (user) {
                removeFavorite(user.id, id);
            }
            await queryClient.invalidateQueries({ queryKey: queryKeys.cars });
        },
    });

    const favoriteCars = cars.filter((car) => {
        const id = getCarId(car);
        return id !== undefined && favoriteIds.includes(id);
    });

    function handleDelete(id: string) {
        if (window.confirm("Czy na pewno chcesz usunąć ten samochód?")) {
            deleteMutation.mutate(id);
        }
    }

    if (isPending) {
        return <Loading message="Pobieranie ulubionych samochodów..." />;
    }

    if (isError) {
        return <p className="alert alert-danger">{error.message}</p>;
    }

    return (
        <section>
            <div className="page-header">
                <h1>Ulubione samochody</h1>
                <span>Liczba ulubionych: {favoriteCars.length}</span>
            </div>
            {deleteMutation.isError && (
                <p className="alert alert-danger">
                    {deleteMutation.error.message}
                </p>
            )}
            {favoriteCars.length === 0 ? (
                <div className="empty-state">
                    <h2>Brak ulubionych samochodów</h2>
                    <p>Nie masz jeszcze żadnych samochodów dodanych do ulubionych.</p>
                </div>
            ) : (
                <CarList cars={favoriteCars} onDelete={handleDelete} />
            )}
        </section>
    );
}
