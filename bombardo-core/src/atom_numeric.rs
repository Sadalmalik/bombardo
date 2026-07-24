// use std::cmp::Ordering;
/*
#[derive(PartialEq, Copy, Clone, Debug)]
enum Type {
    U8   = 0,
    I8   = 1,
    U16  = 2,
    I16  = 3,
    CHAR = 4,
    U32  = 5,
    I32  = 6,
    U64  = 7,
    I64  = 8,
    F32  = 9,
    F64  = 10,
//    BIG  = 11, // BigInteger
}

#[derive(Debug)]
enum Number {
    U8(u8),
    I8(i8),
    U16(u16),
    I16(i16),
    CHAR(char),
    U32(u32),
    I32(i32),
    U64(u64),
    I64(i64),
    F32(f32),
    F64(f64),
//    BIG(BigInt),
}

struct TypeProperties {
    size: i32,
    next: Type,
    signed: bool,
    is_float: bool
}

impl Type {
    // (size, next)
    fn prop(&self) -> TypeProperties {
        match self {
            Type::U8   => TypeProperties { size: 8, next: Type::I16, signed: false, is_float: false },
            Type::I8   => TypeProperties { size: 8, next: Type::I16, signed:  true, is_float: false },
            Type::U16  => TypeProperties { size:16, next: Type::I32, signed: false, is_float: false },
            Type::I16  => TypeProperties { size:16, next: Type::I32, signed:  true, is_float: false },
            Type::CHAR => TypeProperties { size:32, next: Type::U32, signed: false, is_float: false },
            Type::U32  => TypeProperties { size:32, next: Type::I64, signed: false, is_float: false },
            Type::I32  => TypeProperties { size:32, next: Type::I64, signed:  true, is_float: false },
            Type::U64  => TypeProperties { size:64, next: Type::F64, signed: false, is_float: false },
            Type::I64  => TypeProperties { size:64, next: Type::F64, signed:  true, is_float: false },
            Type::F32  => TypeProperties { size:32, next: Type::F32, signed:  true, is_float:  true },
            Type::F64  => TypeProperties { size:64, next: Type::F64, signed:  true, is_float:  true },
        }
    }

    fn from_id(id : i32) -> Type {
        match id {
            0 => Type::U8,
            1 => Type::I8,
            2 => Type::U16,
            3 => Type::I16,
            4 => Type::CHAR,
            5 => Type::U32,
            6 => Type::I32,
            7 => Type::U64,
            8 => Type::I64,
            9 => Type::F32,
           10 => Type::F64,
            _ => { panic!("No number type with number {:?}", id); }
        }
    }

    fn get_max_type(ta: Type, tb: Type) -> Type {
        if ta == tb { return ta; }
        let ap = ta.prop();
        let bp = tb.prop();
        let enlarge = ap.signed ^ bp.signed;
        let signed = ap.signed || bp.signed;
        let mut float = ap.is_float || bp.is_float;
        let mut size = std::cmp::max(ap.size, bp.size);
        if size == 64 && !float {
            float = true;
        }
        if float {
            return if size < 64 { Type::F32 } else { Type::F64 };
        }
        if enlarge {
            size = std::cmp::min(size * 2, 64);
        }
        if signed {
            match size {
                 8 => Type::I8,
                16 => Type::I16,
                32 => Type::I32,
                 _ => Type::I64,
            }
        } else {
            match size {
                 8 => Type::U8,
                16 => Type::U16,
                32 => Type::U32,
                 _ => Type::U64,
            }
        }
    }
}

impl Number {
    fn get_type(n: Number) -> Type {
        match n {
            Number::U8(_) => Type::U8,
            Number::I8(_) => Type::I8,
            Number::U16(_) => Type::U16,
            Number::I16(_) => Type::I16,
            Number::CHAR(_) => Type::CHAR,
            Number::U32(_) => Type::U32,
            Number::I32(_) => Type::I32,
            Number::U64(_) => Type::U64,
            Number::I64(_) => Type::I64,
            Number::F32(_) => Type::F32,
            Number::F64(_) => Type::F64,
        }
    }

    fn get_max_type(a: Number, b: Number) -> Type {
        let ta = Number::get_type(a);
        let tb = Number::get_type(b);
        Type::get_max_type(ta, tb)
    }

    fn to_u8(self: Number) -> Number {
        match self {
            Number::U8(value) => Number::U8(value as u8),
            Number::I8(value) => Number::U8(value as u8),
            Number::U16(value) => Number::U8(value as u8),
            Number::I16(value) => Number::U8(value as u8),
            Number::CHAR(value) => Number::U8(value as u8),
            Number::U32(value) => Number::U8(value as u8),
            Number::I32(value) => Number::U8(value as u8),
            Number::U64(value) => Number::U8(value as u8),
            Number::I64(value) => Number::U8(value as u8),
            Number::F32(value) => Number::U8(value as u8),
            Number::F64(value) => Number::U8(value as u8),
        }
    }

    fn sum(numbers: Vec<Number>) {
        let mut result_type = Number::get_type(numbers[0]);
        for number in numbers.iter().skip(1) {
            let mut number_type = Number::get_type(*number);
            result_type = Type::get_max_type(result_type, number_type);
        }

    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn check_max_types_from_u8() {
        assert_eq!(Number::get_max_type(Number::U8(0), Number::U8(0)),     Type::U8);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::I8(0)),     Type::I16);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::U16(0)),    Type::U16);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::I16(0)),    Type::I32);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::CHAR('0')), Type::U32);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::U32(0)),    Type::U32);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::I64(0)),    Type::F64);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::F32(0.0)),  Type::F32);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::F64(0.0)),  Type::F64);
    }

    #[test]
    fn check_max_types_from_i8() {
        assert_eq!(Number::get_max_type(Number::U8(0), Number::U8(0)),     Type::U8);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::I8(0)),     Type::I16);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::U16(0)),    Type::U16);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::I16(0)),    Type::I32);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::CHAR('0')), Type::U32);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::U32(0)),    Type::U32);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::I64(0)),    Type::F64);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::F32(0.0)),  Type::F32);
        assert_eq!(Number::get_max_type(Number::U8(0), Number::F64(0.0)),  Type::F64);
    }
}

*/