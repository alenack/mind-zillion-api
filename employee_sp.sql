-- 1. Add soft-delete column (false = active, true = deleted)
ALTER TABLE public.employees
ADD COLUMN IF NOT EXISTS is_delete boolean NOT NULL DEFAULT false;

-- 2. Get all active employees
CREATE OR REPLACE FUNCTION public.sp_get_employees()
RETURNS TABLE (
    employee_id integer,
    first_name varchar,
    middle_name varchar,
    last_name varchar,
    mobile_number varchar,
    email varchar
)
LANGUAGE sql
AS $$
    SELECT employee_id, first_name, middle_name, last_name, mobile_number, email
    FROM public.employees
    WHERE is_delete = false
    ORDER BY employee_id;
$$;

-- 3. Insert new employee (is_delete = false)
CREATE OR REPLACE FUNCTION public.sp_insert_employee(
    p_first_name varchar,
    p_middle_name varchar,
    p_last_name varchar,
    p_mobile_number varchar,
    p_email varchar
)
RETURNS TABLE (
    employee_id integer,
    first_name varchar,
    middle_name varchar,
    last_name varchar,
    mobile_number varchar,
    email varchar
)
LANGUAGE sql
AS $$
    INSERT INTO public.employees (first_name, middle_name, last_name, mobile_number, email, is_delete)
    VALUES (p_first_name, p_middle_name, p_last_name, p_mobile_number, p_email, false)
    RETURNING employee_id, first_name, middle_name, last_name, mobile_number, email;
$$;

-- 4. Update existing active employee
CREATE OR REPLACE FUNCTION public.sp_update_employee(
    p_employee_id integer,
    p_first_name varchar,
    p_middle_name varchar,
    p_last_name varchar,
    p_mobile_number varchar,
    p_email varchar
)
RETURNS TABLE (
    employee_id integer,
    first_name varchar,
    middle_name varchar,
    last_name varchar,
    mobile_number varchar,
    email varchar
)
LANGUAGE sql
AS $$
    UPDATE public.employees
    SET first_name = p_first_name,
        middle_name = p_middle_name,
        last_name = p_last_name,
        mobile_number = p_mobile_number,
        email = p_email
    WHERE employee_id = p_employee_id
      AND is_delete = false
    RETURNING employee_id, first_name, middle_name, last_name, mobile_number, email;
$$;

-- 5. Soft-delete employee (sets is_delete = true instead of hard DELETE)
CREATE OR REPLACE FUNCTION public.sp_delete_employee(
    p_employee_id integer
)
RETURNS boolean
LANGUAGE plpgsql
AS $$
DECLARE
    rows_updated integer;
BEGIN
    UPDATE public.employees
    SET is_delete = true
    WHERE employee_id = p_employee_id
      AND is_delete = false;

    GET DIAGNOSTICS rows_updated = ROW_COUNT;
    RETURN rows_updated > 0;
END;
$$;
