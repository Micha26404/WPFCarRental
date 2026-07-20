select cars.id, cars.brand, cars.model, cars.power, cars.engine, cars.year, cars.rent_price,cars.registration, body_types.name as body, fuel_types.name as fuel_type from cars 
join fuel_types on fuel_types.id=cars.fuel_type_id
join body_types on body_types.id=cars.body_type_id 
