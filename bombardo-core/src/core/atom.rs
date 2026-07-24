
struct Pair {
    pub head: Box<Atom>, // car
    pub tail: Box<Atom>, // cdr
}

struct Context {
    pub parent: Option<Box<Atom>>,

}

enum Atom {
    Unused(Box<Atom>), // for pool use
    Nil,
    Symbol(String),
    Pair(Pair),
    Bool(bool),
    // Function(Function),
    Context(Context),
    //Number(Number),
}
